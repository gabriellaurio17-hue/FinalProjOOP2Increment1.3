using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RealEstateSystem;

namespace FinalProjOOP2Increment1._3
{
    public partial class Form35 : Form
    {
        private List<Conversation> conversations = new List<Conversation>();
        private Conversation? selectedConversation;

        public Form35()
        {
            InitializeComponent();
            Load += Form35_Load;
        }

        private void Form35_Load(object? sender, EventArgs e)
        {
            InitializeMessageSystem();
            LoadConversations();
            SetupListViewColumns();
        }

        private void InitializeMessageSystem()
        {
            // Check if user is logged in
            if (GlobalData.CurrentUser == null)
            {
                MessageBox.Show("Please log in to access messages.", "Authentication Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // Load conversations from database
            conversations = LoadConversationsFromDatabase();
        }

        private List<Conversation> LoadConversationsFromDatabase()
        {
            // DATABASE VERSION - Load conversations from Inquiries table
            var conversations = new List<Conversation>();

            try
            {
                // Check if user is logged in
                if (GlobalData.CurrentUser == null)
                {
                    return conversations;
                }

                var userId = GlobalData.CurrentUser.UserId;
                var userRole = GlobalData.CurrentUser.Role.ToString().ToLower();

                DataTable agentsDt;
                int agentPersonId = 0;

                // If user is an agent, load clients who have contacted them
                if (userRole == "agent")
                {
                    // Get the agent's PersonID from the Agents table
                    string agentPersonQuery = "SELECT PersonID FROM Agents WHERE AgentID = ?";
                    var agentPersonResult = DatabaseHelper.ExecuteScalar(agentPersonQuery,
                        new OleDbParameter("@AgentID", userId) { OleDbType = OleDbType.Integer });

                    if (agentPersonResult == null || agentPersonResult == DBNull.Value)
                    {
                        return conversations;
                    }

                    agentPersonId = Convert.ToInt32(agentPersonResult);

                    // Get distinct clients who have contacted this agent
                    string clientQuery = @"
                        SELECT DISTINCT i.ClientID, p.FullName
                        FROM ((Inquiries i
                        INNER JOIN Properties pr ON i.PropertyID = pr.PropertyID)
                        INNER JOIN Agents a ON pr.AgentID = a.AgentID)
                        INNER JOIN Persons p ON i.ClientID = p.PersonID
                        WHERE a.PersonID = ?";

                    agentsDt = DatabaseHelper.ExecuteQuery(clientQuery,
                        new OleDbParameter("@PersonID", agentPersonId) { OleDbType = OleDbType.Integer });
                }
                else
                {
                    // Client view: Get distinct agents this user has contacted
                    string agentQuery = @"
                        SELECT DISTINCT a.PersonID, p.FullName
                        FROM ((Inquiries i
                        INNER JOIN Properties pr ON i.PropertyID = pr.PropertyID)
                        INNER JOIN Agents a ON pr.AgentID = a.AgentID)
                        INNER JOIN Persons p ON a.PersonID = p.PersonID
                        WHERE i.ClientID = ?";

                    agentsDt = DatabaseHelper.ExecuteQuery(agentQuery,
                        new OleDbParameter("@ClientID", userId) { OleDbType = OleDbType.Integer });
                }

                foreach (DataRow row in agentsDt.Rows)
                {
                    int personId;
                    string personName;
                    bool isAgentView = userRole == "agent";

                    if (isAgentView)
                    {
                        // Agent view: row contains ClientID and client FullName
                        personId = Convert.ToInt32(row["ClientID"]);
                        personName = row["FullName"]?.ToString() ?? "Unknown Client";
                    }
                    else
                    {
                        // Client view: row contains PersonID and agent FullName
                        personId = Convert.ToInt32(row["PersonID"]);
                        personName = row["FullName"]?.ToString() ?? "Unknown Agent";
                    }

                    // Get messages for this conversation from Messages table
                    DataTable messagesDt;
                    if (isAgentView)
                    {
                        // Agent view: Get messages from this client
                        string messagesQuery = @"
                            SELECT m.MessageText, m.MessageDate, m.SenderRole
                            FROM Messages m
                            INNER JOIN Inquiries i ON m.InquiryID = i.InquiryID
                            WHERE i.ClientID = ?
                            ORDER BY m.MessageDate";

                        messagesDt = DatabaseHelper.ExecuteQuery(messagesQuery,
                            new OleDbParameter("@ClientID", personId) { OleDbType = OleDbType.Integer });
                    }
                    else
                    {
                        // Client view: Get messages to/from this agent
                        // Get the agent's AgentID
                        string agentIdQuery = "SELECT AgentID FROM Agents WHERE PersonID = ?";
                        var agentIdResult = DatabaseHelper.ExecuteScalar(agentIdQuery,
                            new OleDbParameter("@PersonID", personId) { OleDbType = OleDbType.Integer });

                        int agentId = agentIdResult != null && agentIdResult != DBNull.Value ? Convert.ToInt32(agentIdResult) : 0;

                        string messagesQuery = @"
                            SELECT m.MessageText, m.MessageDate, m.SenderRole
                            FROM Messages m
                            INNER JOIN Inquiries i ON m.InquiryID = i.InquiryID
                            WHERE i.ClientID = ? AND (m.SenderID = ? OR m.ReceiverID = ?)
                            ORDER BY m.MessageDate";

                        messagesDt = DatabaseHelper.ExecuteQuery(messagesQuery,
                            new OleDbParameter("@ClientID", userId) { OleDbType = OleDbType.Integer },
                            new OleDbParameter("@AgentID", agentId) { OleDbType = OleDbType.Integer },
                            new OleDbParameter("@AgentID2", agentId) { OleDbType = OleDbType.Integer });
                    }

                    var messages = new List<Message>();
                    DateTime lastMessageTime = DateTime.MinValue;
                    string lastMessage = "";

                    foreach (DataRow msgRow in messagesDt.Rows)
                    {
                        bool isFromUser = msgRow["SenderRole"]?.ToString() != "Agent";
                        string content = msgRow["MessageText"]?.ToString() ?? "";
                        DateTime msgTime = Convert.ToDateTime(msgRow["MessageDate"]);

                        messages.Add(new Message
                        {
                            Sender = isFromUser ? "You" : personName,
                            Content = content,
                            Time = msgTime,
                            IsFromUser = isFromUser
                        });

                        if (msgTime > lastMessageTime)
                        {
                            lastMessageTime = msgTime;
                            lastMessage = content;
                        }
                    }

                    conversations.Add(new Conversation
                    {
                        Id = personId,
                        RecipientName = personName,
                        RecipientType = isAgentView ? "Client" : "Agent",
                        LastMessage = lastMessage,
                        LastMessageTime = lastMessageTime,
                        IsOnline = false,
                        Messages = messages
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading conversations: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return conversations;
        }

        private void SetupListViewColumns()
        {
            // Setup conversations list view
            listViewConversations.Columns.Clear();
            listViewConversations.Columns.Add("Name", 150);
            listViewConversations.Columns.Add("Last Message", 120);
            listViewConversations.Columns.Add("Time", 80);

            // Setup messages list view
            listViewMessages.Columns.Clear();
            listViewMessages.Columns.Add("Message", 800);
        }

        private void LoadConversations()
        {
            try
            {
                listViewConversations.Items.Clear();

                foreach (var conversation in conversations)
                {
                    var item = new ListViewItem(new[]
                    {
                        conversation.RecipientName,
                        conversation.LastMessage.Length > 20 ? conversation.LastMessage.Substring(0, 20) + "..." : conversation.LastMessage,
                        GetRelativeTime(conversation.LastMessageTime)
                    });
                    item.Tag = conversation;
                    listViewConversations.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading conversations: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetRelativeTime(DateTime time)
        {
            var span = DateTime.Now - time;
            if (span.TotalMinutes < 60)
                return $"{(int)span.TotalMinutes}m ago";
            if (span.TotalHours < 24)
                return $"{(int)span.TotalHours}h ago";
            return $"{(int)span.TotalDays}d ago";
        }

        private void LoadMessages(Conversation conversation)
        {
            try
            {
                listViewMessages.Items.Clear();

                foreach (var message in conversation.Messages)
                {
                    var item = new ListViewItem(new[]
                    {
                        $"{message.Time:HH:mm} - {message.Sender}: {message.Content}"
                    });
                    item.BackColor = message.IsFromUser ? ThemeColors.HoverBackground : ThemeColors.PanelBackground;
                    listViewMessages.Items.Add(item);
                }

                // Scroll to bottom
                listViewMessages.EnsureVisible(listViewMessages.Items.Count - 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading messages: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listViewConversations_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listViewConversations.SelectedItems.Count > 0)
            {
                selectedConversation = listViewConversations.SelectedItems[0].Tag as Conversation;
                if (selectedConversation != null)
                {
                    lblRecipientName.Text = selectedConversation.RecipientName;
                    lblRecipientStatus.Text = selectedConversation.RecipientType + (selectedConversation.IsOnline ? " • Online" : " • Offline");
                    LoadMessages(selectedConversation);
                }
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            var searchTerm = txtSearchMessages.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                LoadConversations();
                return;
            }

            var filteredConversations = conversations.Where(c =>
                c.RecipientName.ToLower().Contains(searchTerm) ||
                c.LastMessage.ToLower().Contains(searchTerm)).ToList();

            listViewConversations.Items.Clear();
            foreach (var conversation in filteredConversations)
            {
                var item = new ListViewItem(new[]
                {
                    conversation.RecipientName,
                    conversation.LastMessage.Length > 20 ? conversation.LastMessage.Substring(0, 20) + "..." : conversation.LastMessage,
                    GetRelativeTime(conversation.LastMessageTime)
                });
                item.Tag = conversation;
                listViewConversations.Items.Add(item);
            }
        }

        private void btnSendMessage_Click(object? sender, EventArgs e)
        {
            if (selectedConversation == null)
            {
                MessageBox.Show("Please select a conversation first.", "No Conversation Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var messageText = txtMessageInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(messageText))
            {
                MessageBox.Show("Please enter a message.", "Empty Message",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // DATABASE VERSION - Save message to Inquiries table
                // Get a property ID for this agent (use first property associated with the agent)
                string propertyQuery = @"
                    SELECT TOP 1 p.PropertyID
                    FROM Properties p
                    INNER JOIN Agents a ON p.AgentID = a.AgentID
                    WHERE a.PersonID = ?";

                var propertyDt = DatabaseHelper.ExecuteQuery(propertyQuery,
                    new OleDbParameter("@PersonID", selectedConversation.Id) { OleDbType = OleDbType.Integer });

                if (propertyDt.Rows.Count == 0)
                {
                    MessageBox.Show("Could not find a property for this agent.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int propertyId = Convert.ToInt32(propertyDt.Rows[0]["PropertyID"]);

                // Insert new inquiry/message
                string insertQuery = "INSERT INTO Inquiries (PropertyID, ClientID, AgentID, InquiryDate, Notes, Status) VALUES (?, ?, ?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(insertQuery,
                    new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@ClientID", GlobalData.CurrentUser.UserId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@AgentID", selectedConversation.Id) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@InquiryDate", DateTime.Now) { OleDbType = OleDbType.Date },
                    new OleDbParameter("@Notes", messageText) { OleDbType = OleDbType.LongVarWChar },
                    new OleDbParameter("@Status", "New") { OleDbType = OleDbType.VarChar });

                // Get the newly inserted InquiryID
                string getInquiryIdQuery = "SELECT MAX(InquiryID) FROM Inquiries WHERE PropertyID = ? AND ClientID = ? AND AgentID = ?";
                var inquiryIdResult = DatabaseHelper.ExecuteScalar(getInquiryIdQuery,
                    new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@ClientID", GlobalData.CurrentUser.UserId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@AgentID", selectedConversation.Id) { OleDbType = OleDbType.Integer });

                if (inquiryIdResult != null && inquiryIdResult != DBNull.Value)
                {
                    int inquiryId = Convert.ToInt32(inquiryIdResult);

                    // Get the agent's AgentID for the ReceiverID
                    string getAgentIdQuery = "SELECT AgentID FROM Agents WHERE PersonID = ?";
                    var agentIdResult = DatabaseHelper.ExecuteScalar(getAgentIdQuery,
                        new OleDbParameter("@PersonID", selectedConversation.Id) { OleDbType = OleDbType.Integer });

                    int receiverId = agentIdResult != null && agentIdResult != DBNull.Value ? Convert.ToInt32(agentIdResult) : selectedConversation.Id;

                    // Insert into Messages table
                    string messageQuery = "INSERT INTO Messages (InquiryID, SenderID, ReceiverID, SenderRole, ReceiverRole, MessageText, MessageDate, IsRead) VALUES (?, ?, ?, ?, ?, ?, ?, ?)";
                    DatabaseHelper.ExecuteNonQuery(messageQuery,
                        new OleDbParameter("@InquiryID", inquiryId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@SenderID", GlobalData.CurrentUser.UserId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@ReceiverID", receiverId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@SenderRole", "Client") { OleDbType = OleDbType.VarChar },
                        new OleDbParameter("@ReceiverRole", "Agent") { OleDbType = OleDbType.VarChar },
                        new OleDbParameter("@MessageText", messageText) { OleDbType = OleDbType.LongVarWChar },
                        new OleDbParameter("@MessageDate", DateTime.Now) { OleDbType = OleDbType.Date },
                        new OleDbParameter("@IsRead", false) { OleDbType = OleDbType.Boolean });
                }

                // Add message to conversation
                var newMessage = new Message
                {
                    Sender = "You",
                    Content = messageText,
                    Time = DateTime.Now,
                    IsFromUser = true
                };

                selectedConversation.Messages.Add(newMessage);
                selectedConversation.LastMessage = messageText;
                selectedConversation.LastMessageTime = DateTime.Now;

                // Refresh UI
                LoadMessages(selectedConversation);
                LoadConversations();

                // Clear input
                txtMessageInput.Clear();

                MessageBox.Show("Message sent successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending message: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAttachFile_Click(object? sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select File to Attach";
                openFileDialog.Filter = "All Files (*.*)|*.*|Images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|Documents (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var fileName = System.IO.Path.GetFileName(openFileDialog.FileName);
                    MessageBox.Show($"File '{fileName}' attached successfully!\n\n" +
                        "In a full implementation, this file would be uploaded and available for download.",
                        "File Attached", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnNewMessage_Click(object? sender, EventArgs e)
        {
            // In a real implementation, this would open a new message composition dialog
            MessageBox.Show("New message feature coming soon!\n\n" +
                "This would allow you to:\n" +
                "- Search for agents by name or specialty\n" +
                "- Start new conversations\n" +
                "- Send initial inquiries about properties",
                "New Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteConversation_Click(object? sender, EventArgs e)
        {
            if (selectedConversation == null)
            {
                MessageBox.Show("Please select a conversation first.", "No Conversation Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete the conversation with {selectedConversation.RecipientName}?\n\n" +
                "This action cannot be undone.",
                "Delete Conversation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    conversations.Remove(selectedConversation);
                    LoadConversations();

                    // Clear message area
                    listViewMessages.Items.Clear();
                    lblRecipientName.Text = "Select a conversation";
                    lblRecipientStatus.Text = "";
                    selectedConversation = null;

                    MessageBox.Show("Conversation deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting conversation: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnArchiveConversation_Click(object? sender, EventArgs e)
        {
            if (selectedConversation == null)
            {
                MessageBox.Show("Please select a conversation first.", "No Conversation Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // In a real implementation, this would move conversation to archive
                MessageBox.Show($"Conversation with {selectedConversation.RecipientName} archived successfully!\n\n" +
                    "In a full implementation, this conversation would be moved to your archive folder and can be restored later.",
                    "Conversation Archived", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error archiving conversation: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblHome_Click(object? sender, EventArgs e)
        {
            FormManager.NavigateTo<Form11>(this);
        }

        private void lblDashboard_Click(object? sender, EventArgs e)
        {
            FormManager.NavigateTo<Form16>(this);
        }

        private void lblStatistics_Click(object? sender, EventArgs e)
        {
            FormManager.NavigateTo<Form33>(this);
        }

        private void lblProfile_Click(object? sender, EventArgs e)
        {
            FormManager.NavigateTo<Form34>(this);
        }

        private void lblExit_Click(object? sender, EventArgs e)
        {
            GlobalData.Logout();
            FormManager.NavigateTo<Form7>(this);
        }

        private void lblProperties_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo<Form17>(this);

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    // Helper classes for message system
    public class Conversation
    {
        public int Id { get; set; }
        public string RecipientName { get; set; } = "";
        public string RecipientType { get; set; } = "";
        public string LastMessage { get; set; } = "";
        public DateTime LastMessageTime { get; set; }
        public bool IsOnline { get; set; }
        public List<Message> Messages { get; set; } = new List<Message>();
    }

    public class Message
    {
        public string Sender { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime Time { get; set; }
        public bool IsFromUser { get; set; }
    }
}
