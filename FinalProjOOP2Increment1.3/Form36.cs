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
    public partial class Form36 : Form
    {
        private List<Conversation> conversations = new List<Conversation>();
        private Conversation? selectedConversation;

        public Form36()
        {
            InitializeComponent();
            Load += Form36_Load;
        }

        private void Form36_Load(object? sender, EventArgs e)
        {
            InitializeMessageSystem();
            LoadConversations();
            SetupListViewColumns();
        }

        private void InitializeMessageSystem()
        {
            // Check if user or agent is logged in
            if (GlobalData.CurrentUser == null && GlobalData.CurrentAgent == null)
            {
                MessageBox.Show("Please log in to access messages.", "Authentication Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // Setup navigation handlers - Agent forms
            lblHome.Click += (s, e) => FormManager.NavigateTo<Form19>(this);
            lblDashboard.Click += (s, e) => FormManager.NavigateTo<Form19>(this);
            lblProperties.Click += (s, e) => FormManager.NavigateTo<Form20>(this);
            lblInquiries.Click += (s, e) => FormManager.NavigateTo<Form22>(this);
            lblTransactions.Click += (s, e) => FormManager.NavigateTo<Form23>(this);
            lblExit.Click += (s, e) => { GlobalData.Logout(); FormManager.NavigateTo<Form7>(this); };

            // Setup message handlers
            btnSendMessage.Click += btnSendMessage_Click;
            btnAttachFile.Click += btnAttachFile_Click;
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
                conversations = GetAgentConversationsFromDatabase();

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

        private List<Conversation> GetAgentConversationsFromDatabase()
        {
            var agentConversations = new List<Conversation>();

            try
            {
                // Use GlobalData.CurrentAgent for agents, fallback to GlobalData.CurrentUser
                if (GlobalData.CurrentAgent == null && GlobalData.CurrentUser == null)
                {
                    return agentConversations;
                }

                int agentPersonId;
                if (GlobalData.CurrentAgent != null)
                {
                    agentPersonId = GlobalData.CurrentAgent.PersonId;
                }
                else
                {
                    var userId = GlobalData.CurrentUser?.UserId ?? 0;
                    var userRole = GlobalData.CurrentUser?.Role.ToString().ToLower() ?? "";

                    if (userRole != "agent")
                    {
                        return agentConversations;
                    }

                    // Get the agent's PersonID from the Agents table
                    string agentPersonQuery = "SELECT PersonID FROM Agents WHERE AgentID = ?";
                    var agentPersonResult = DatabaseHelper.ExecuteScalar(agentPersonQuery,
                        new OleDbParameter("@AgentID", userId) { OleDbType = OleDbType.Integer });

                    if (agentPersonResult == null || agentPersonResult == DBNull.Value)
                    {
                        return agentConversations;
                    }

                    agentPersonId = Convert.ToInt32(agentPersonResult);
                }

                // Use a dictionary to track unique clients
                var clientDict = new Dictionary<int, (string name, string lastMessage, DateTime lastTime)>();

                // Get the agent's AgentID
                string agentAgentIdQuery = "SELECT AgentID FROM Agents WHERE PersonID = ?";
                var agentIdResult = DatabaseHelper.ExecuteScalar(agentAgentIdQuery,
                    new OleDbParameter("@PersonID", agentPersonId) { OleDbType = OleDbType.Integer });
                
                int agentAgentId = agentIdResult != null && agentIdResult != DBNull.Value ? Convert.ToInt32(agentIdResult) : 0;

                // Get distinct clients who have contacted this agent via Messages table
                string clientQuery = @"
                    SELECT DISTINCT i.ClientID, p.FullName, m.MessageText, m.MessageDate
                    FROM (Messages m
                    INNER JOIN Inquiries i ON m.InquiryID = i.InquiryID)
                    LEFT JOIN Persons p ON i.ClientID = p.PersonID
                    WHERE m.ReceiverID = ? AND m.ReceiverRole = 'Agent'
                    ORDER BY m.MessageDate DESC";

                var clientsDt = DatabaseHelper.ExecuteQuery(clientQuery,
                    new OleDbParameter("@ReceiverID", agentAgentId) { OleDbType = OleDbType.Integer });

                foreach (DataRow row in clientsDt.Rows)
                {
                    int clientId = Convert.ToInt32(row["ClientID"]);
                    string clientName = row["FullName"]?.ToString() ?? $"Client {clientId}";
                    string message = row["MessageText"]?.ToString() ?? "No message";
                    DateTime messageDate = row["MessageDate"] != DBNull.Value ? Convert.ToDateTime(row["MessageDate"]) : DateTime.MinValue;

                    if (!clientDict.ContainsKey(clientId))
                    {
                        clientDict[clientId] = (clientName, message, messageDate);
                    }
                    else
                    {
                        // Update if this is a more recent message
                        if (messageDate > clientDict[clientId].lastTime)
                        {
                            clientDict[clientId] = (clientName, message, messageDate);
                        }
                    }
                }

                foreach (var kvp in clientDict)
                {
                    agentConversations.Add(new Conversation
                    {
                        Id = kvp.Key,
                        RecipientName = kvp.Value.name,
                        LastMessage = kvp.Value.lastMessage,
                        LastMessageTime = kvp.Value.lastTime,
                        RecipientType = "Client"
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading conversations: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return agentConversations;
        }

        private void LoadMessages(Conversation conversation)
        {
            try
            {
                if (conversation == null) return;

                selectedConversation = conversation;
                lblRecipientName.Text = conversation.RecipientName;
                lblRecipientStatus.Text = conversation.RecipientType + (conversation.IsOnline ? " • Online" : " • Offline");

                listViewMessages.Items.Clear();

                int agentPersonId;
                if (GlobalData.CurrentAgent != null)
                {
                    agentPersonId = GlobalData.CurrentAgent.PersonId;
                }
                else
                {
                    var userId = GlobalData.CurrentUser?.UserId ?? 0;
                    string agentPersonQuery = "SELECT PersonID FROM Agents WHERE AgentID = ?";
                    var agentPersonResult = DatabaseHelper.ExecuteScalar(agentPersonQuery,
                        new OleDbParameter("@AgentID", userId) { OleDbType = OleDbType.Integer });

                    if (agentPersonResult == null || agentPersonResult == DBNull.Value)
                    {
                        return;
                    }

                    agentPersonId = Convert.ToInt32(agentPersonResult);
                }

                // Get the agent's AgentID
                string agentAgentIdQuery = "SELECT AgentID FROM Agents WHERE PersonID = ?";
                var agentIdResult = DatabaseHelper.ExecuteScalar(agentAgentIdQuery,
                    new OleDbParameter("@PersonID", agentPersonId) { OleDbType = OleDbType.Integer });
                
                int agentAgentId = agentIdResult != null && agentIdResult != DBNull.Value ? Convert.ToInt32(agentIdResult) : 0;

                // Get messages for this conversation from Messages table
                string messagesQuery = @"
                    SELECT m.MessageText, m.MessageDate, m.SenderRole, m.SenderID
                    FROM Messages m
                    INNER JOIN Inquiries i ON m.InquiryID = i.InquiryID
                    WHERE i.ClientID = ? AND (m.SenderID = ? OR m.ReceiverID = ?)
                    ORDER BY m.MessageDate";

                var messagesDt = DatabaseHelper.ExecuteQuery(messagesQuery,
                    new OleDbParameter("@ClientID", conversation.Id) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@AgentID", agentAgentId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@AgentID2", agentAgentId) { OleDbType = OleDbType.Integer });

                foreach (DataRow row in messagesDt.Rows)
                {
                    bool isFromAgent = row["SenderRole"]?.ToString() == "Agent";
                    var message = new ListViewItem(row["MessageText"]?.ToString() ?? "");

                    if (isFromAgent)
                    {
                        message.ForeColor = Color.FromArgb(123, 63, 0);
                    }
                    else
                    {
                        message.ForeColor = Color.FromArgb(44, 62, 107);
                    }

                    listViewMessages.Items.Add(message);
                }

                // Mark messages as read
                MarkMessagesAsRead(conversation.Id, agentPersonId, agentAgentId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading messages: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MarkMessagesAsRead(int clientId, int agentPersonId, int agentAgentId)
        {
            try
            {
                // Update IsRead in Messages table for messages from this client to the agent
                string updateQuery = @"
                    UPDATE Messages m
                    SET m.IsRead = True
                    WHERE m.InquiryID IN (
                        SELECT i.InquiryID FROM Inquiries i
                        WHERE i.ClientID = ?
                    ) AND m.ReceiverID = ? AND m.ReceiverRole = 'Agent' AND m.IsRead = False";

                DatabaseHelper.ExecuteNonQuery(updateQuery,
                    new OleDbParameter("@ClientID", clientId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@ReceiverID", agentAgentId) { OleDbType = OleDbType.Integer });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error marking messages as read: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSendMessage_Click(object? sender, EventArgs e)
        {
            try
            {
                if (selectedConversation == null)
                {
                    MessageBox.Show("Please select a conversation first.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMessageInput.Text))
                {
                    MessageBox.Show("Please enter a message.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int agentPersonId;
                int userId;
                
                if (GlobalData.CurrentAgent != null)
                {
                    agentPersonId = GlobalData.CurrentAgent.PersonId;
                    // Get AgentID from database for the logged-in agent
                    string agentIdQuery = "SELECT AgentID FROM Agents WHERE PersonID = ?";
                    var agentIdResult = DatabaseHelper.ExecuteScalar(agentIdQuery,
                        new OleDbParameter("@PersonID", agentPersonId) { OleDbType = OleDbType.Integer });

                    if (agentIdResult == null || agentIdResult == DBNull.Value)
                    {
                        MessageBox.Show("Agent ID not found.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    userId = Convert.ToInt32(agentIdResult);
                }
                else
                {
                    userId = GlobalData.CurrentUser?.UserId ?? 0;
                    string agentPersonQuery = "SELECT PersonID FROM Agents WHERE AgentID = ?";
                    var agentPersonResult = DatabaseHelper.ExecuteScalar(agentPersonQuery,
                        new OleDbParameter("@AgentID", userId) { OleDbType = OleDbType.Integer });

                    if (agentPersonResult == null || agentPersonResult == DBNull.Value)
                    {
                        MessageBox.Show("Agent not found.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    agentPersonId = Convert.ToInt32(agentPersonResult);
                }

                // Get an InquiryID for this client to link with the message
                // If no inquiry exists, create one first
                string inquiryQuery = "SELECT TOP 1 InquiryID FROM Inquiries WHERE ClientID = ?";
                var inquiryDt = DatabaseHelper.ExecuteQuery(inquiryQuery,
                    new OleDbParameter("@ClientID", selectedConversation.Id) { OleDbType = OleDbType.Integer });

                int inquiryId;
                if (inquiryDt.Rows.Count == 0)
                {
                    // Create a new inquiry first
                    // Get one of the agent's properties
                    string propertyQuery = "SELECT TOP 1 PropertyID FROM Properties WHERE AgentID = ?";
                    var propertyDt = DatabaseHelper.ExecuteQuery(propertyQuery,
                        new OleDbParameter("@AgentID", userId) { OleDbType = OleDbType.Integer });

                    if (propertyDt.Rows.Count == 0)
                    {
                        MessageBox.Show("No properties found. Cannot send message.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int propertyId = Convert.ToInt32(propertyDt.Rows[0]["PropertyID"]);

                    // Insert new inquiry
                    string insertInquiryQuery = "INSERT INTO Inquiries (PropertyID, ClientID, AgentID, InquiryDate, Notes, Status) VALUES (?, ?, ?, ?, ?, ?)";
                    DatabaseHelper.ExecuteNonQuery(insertInquiryQuery,
                        new OleDbParameter("@PropertyID", propertyId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@ClientID", selectedConversation.Id) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@AgentID", userId) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@InquiryDate", DateTime.Now) { OleDbType = OleDbType.Date },
                        new OleDbParameter("@Notes", "Initial conversation") { OleDbType = OleDbType.LongVarWChar },
                        new OleDbParameter("@Status", "Contacted") { OleDbType = OleDbType.VarChar });

                    // Get the newly created InquiryID
                    var newInquiryIdResult = DatabaseHelper.ExecuteScalar(
                        "SELECT MAX(InquiryID) FROM Inquiries WHERE ClientID = ? AND AgentID = ?",
                        new OleDbParameter("@ClientID", selectedConversation.Id) { OleDbType = OleDbType.Integer },
                        new OleDbParameter("@AgentID", userId) { OleDbType = OleDbType.Integer });

                    if (newInquiryIdResult == null || newInquiryIdResult == DBNull.Value)
                    {
                        MessageBox.Show("Failed to create inquiry. Cannot send message.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    inquiryId = Convert.ToInt32(newInquiryIdResult);
                }
                else
                {
                    inquiryId = Convert.ToInt32(inquiryDt.Rows[0]["InquiryID"]);
                }

                // Insert agent message into Messages table
                string insertQuery = "INSERT INTO Messages (InquiryID, SenderID, ReceiverID, SenderRole, ReceiverRole, MessageText, MessageDate, IsRead) VALUES (?, ?, ?, ?, ?, ?, ?, ?)";
                DatabaseHelper.ExecuteNonQuery(insertQuery,
                    new OleDbParameter("@InquiryID", inquiryId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@SenderID", userId) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@ReceiverID", selectedConversation.Id) { OleDbType = OleDbType.Integer },
                    new OleDbParameter("@SenderRole", "Agent") { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@ReceiverRole", "Client") { OleDbType = OleDbType.VarChar },
                    new OleDbParameter("@MessageText", txtMessageInput.Text) { OleDbType = OleDbType.LongVarWChar },
                    new OleDbParameter("@MessageDate", DateTime.Now) { OleDbType = OleDbType.Date },
                    new OleDbParameter("@IsRead", false) { OleDbType = OleDbType.Boolean });

                // Clear message box and refresh
                txtMessageInput.Clear();
                LoadMessages(selectedConversation);
                LoadConversations();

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
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "All files (*.*)|*.*|Text files (*.txt)|*.txt|PDF files (*.pdf)|*.pdf";
                    openFileDialog.FilterIndex = 1;
                    openFileDialog.RestoreDirectory = true;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = openFileDialog.FileName;
                        string fileName = System.IO.Path.GetFileName(filePath);

                        // Add file info to message
                        txtMessageInput.Text += $"[Attached: {fileName}]";

                        MessageBox.Show($"File {fileName} attached to message.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error attaching file: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listViewConversations_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                if (listViewConversations.SelectedItems.Count > 0)
                {
                    var selectedItem = listViewConversations.SelectedItems[0];
                    var conversation = selectedItem.Tag as Conversation;
                    if (conversation != null)
                    {
                        selectedConversation = conversation;
                        lblRecipientName.Text = conversation.RecipientName;
                        lblRecipientStatus.Text = conversation.RecipientType + (conversation.IsOnline ? " • Online" : " • Offline");
                        LoadMessages(conversation);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting conversation: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnNewMessage_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("New message feature coming soon!\n\n" +
                "This would allow you to:\n" +
                "- Search for clients by name or property\n" +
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

        private void panelHeader_Paint(object? sender, PaintEventArgs e)
        {
            // Header paint event - can be used for custom drawing if needed
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
