
using System;
using System.Collections.Generic;

namespace RealEstateSystem
{
    public abstract class Person
    {
        private int _personId;
        private string _fullName = string.Empty;
        private string _contactNo = string.Empty;
        private string _email = string.Empty;

        public int PersonId
        {
            get { return _personId; }
            set { _personId = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty.");
                _fullName = value;
            }
        }

        public string ContactNo
        {
            get { return _contactNo; }
            set { _contactNo = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public Person(int id, string fullName, string contactNo, string email)
        {
            _personId  = id;
            FullName   = fullName;
            _contactNo = contactNo;
            _email     = email;
        }

        public abstract string GetRole();

        public virtual string GetInfo()
        {
            return $"[{GetRole()}] {FullName} | {ContactNo} | {Email}";
        }
    }

    public class Agent : Person
    {
        private List<Property> _assignedProperties;
        private string _licenseNumber = string.Empty;
        private DateTime _hireDate;
        private decimal _commissionRate;

        public List<Property> AssignedProperties
        {
            get { return _assignedProperties; }
        }

        public string LicenseNumber
        {
            get { return _licenseNumber; }
            set { _licenseNumber = value; }
        }

        public DateTime HireDate
        {
            get { return _hireDate; }
            set { _hireDate = value; }
        }

        public decimal CommissionRate
        {
            get { return _commissionRate; }
            set { _commissionRate = value; }
        }

        public Agent(int id, string fullName, string contactNo, string email)
            : base(id, fullName, contactNo, email)
        {
            _assignedProperties = new List<Property>();
            _hireDate = DateTime.Now;
            _commissionRate = 0.03m; // Default 3% commission
        }

        public override string GetRole()
        {
            return "Agent";
        }

        public void AssignProperty(Property property)
        {
            if (property == null)
                throw new ArgumentNullException("Property cannot be null.");
            _assignedProperties.Add(property);
            Console.WriteLine($"Property '{property.Title}' assigned to Agent {FullName}.");
        }

        public List<Property> GetAssignedProperties()
        {
            return _assignedProperties;
        }

        public int GetTransactionCount(List<Transaction> transactions)
        {
            int count = 0;
            foreach (Transaction t in transactions)
            {
                if (t.AgentId == this.PersonId)
                    count++;
            }
            return count;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Properties Handled: {_assignedProperties.Count}";
        }
    }

    public class Client : Person
    {
        public enum ClientTypeEnum { Buyer, Renter }

        private ClientTypeEnum _clientType;
        private List<Inquiry> _inquiries;
        private decimal _budgetRange;
        private string _preferredLocation = string.Empty;

        public ClientTypeEnum ClientType
        {
            get { return _clientType; }
            set { _clientType = value; }
        }

        public decimal BudgetRange
        {
            get { return _budgetRange; }
            set { _budgetRange = value; }
        }

        public string PreferredLocation
        {
            get { return _preferredLocation; }
            set { _preferredLocation = value; }
        }

        public Client(int id, string fullName, string contactNo, string email, ClientTypeEnum clientType)
            : base(id, fullName, contactNo, email)
        {
            _clientType = clientType;
            _inquiries  = new List<Inquiry>();
            _budgetRange = 0;
            _preferredLocation = string.Empty;
        }

        public override string GetRole()
        {
            return _clientType.ToString();
        }

        public void AddInquiry(Inquiry inquiry)
        {
            _inquiries.Add(inquiry);
        }

        public List<Inquiry> GetInquiries()
        {
            return _inquiries;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Type: {_clientType} | Inquiries: {_inquiries.Count}";
        }
    }

    public abstract class Property
    {
        public enum StatusEnum { Available, Reserved, Sold, Rented }

        private int _propertyId;
        private string _title = string.Empty;
        private string _location = string.Empty;
        private decimal _price;
        private StatusEnum _status;
        private int _agentId;
        private DateTime _dateListed;

        public int PropertyId
        {
            get { return _propertyId; }
            set { _propertyId = value; }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Property title cannot be empty.");
                _title = value;
            }
        }

        public string Location
        {
            get { return _location; }
            set { _location = value; }
        }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public StatusEnum Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public int AgentId
        {
            get { return _agentId; }
            set { _agentId = value; }
        }

        public DateTime DateListed
        {
            get { return _dateListed; }
            set { _dateListed = value; }
        }

        public Property(int id, string title, string location, decimal price, int agentId)
        {
            _propertyId = id;
            Title       = title;
            _location   = location;
            Price       = price;
            _agentId    = agentId;
            _status     = StatusEnum.Available;
            _dateListed = DateTime.Now;
        }

        public void UpdateStatus(StatusEnum newStatus)
        {
            _status = newStatus;
            Console.WriteLine($"Property '{_title}' status updated to: {newStatus}");
        }

        public abstract string GetPropertyType();
        public virtual string GetDetails()
        {
            return $"[{GetPropertyType()}] {_title} | {_location} | ₱{_price:N0} | Status: {_status}";
        }
    }


    public class HouseAndLot : Property
    {
        private int _bedrooms;
        private int _bathrooms;
        private double _lotArea;
        private string _description = string.Empty;

        public int Bedrooms   { get { return _bedrooms; }   set { _bedrooms = value; } }
        public int Bathrooms  { get { return _bathrooms; }  set { _bathrooms = value; } }
        public double LotArea { get { return _lotArea; }    set { _lotArea = value; } }
        public string Description { get { return _description; } set { _description = value; } }

        public HouseAndLot(int id, string title, string location, decimal price,
                           int agentId, int bedrooms, int bathrooms, double lotArea)
            : base(id, title, location, price, agentId)
        {
            _bedrooms  = bedrooms;
            _bathrooms = bathrooms;
            _lotArea   = lotArea;
        }

        public override string GetPropertyType()
        {
            return "House & Lot";
        }

        public override string GetDetails()
        {
            return base.GetDetails() +
                   $" | Beds: {_bedrooms} | Baths: {_bathrooms} | Lot: {_lotArea} sqm";
        }
    }

    public class Condominium : Property
    {
        private string _unitNumber = string.Empty;
        private int _floorLevel;
        private double _floorArea;
        private string _description = string.Empty;

        public string UnitNumber { get { return _unitNumber; } set { _unitNumber = value; } }
        public int FloorLevel    { get { return _floorLevel; } set { _floorLevel = value; } }
        public double FloorArea  { get { return _floorArea; }  set { _floorArea = value; } }
        public string Description { get { return _description; } set { _description = value; } }

        public Condominium(int id, string title, string location, decimal price,
                           int agentId, string unitNumber, int floorLevel, double floorArea)
            : base(id, title, location, price, agentId)
        {
            _unitNumber = unitNumber;
            _floorLevel = floorLevel;
            _floorArea  = floorArea;
        }

        public override string GetPropertyType()
        {
            return "Condominium";
        }

        public override string GetDetails()
        {
            return base.GetDetails() +
                   $" | Unit: {_unitNumber} | Floor: {_floorLevel} | Area: {_floorArea} sqm";
        }
    }

    public class CommercialLot : Property
    {
        private double _lotArea;
        private string _zoning;

        public double LotArea { get { return _lotArea; } set { _lotArea = value; } }
        public string Zoning  { get { return _zoning; }  set { _zoning = value; } }

        public CommercialLot(int id, string title, string location, decimal price,
                             int agentId, double lotArea, string zoning)
            : base(id, title, location, price, agentId)
        {
            _lotArea = lotArea;
            _zoning  = zoning;
        }

        public override string GetPropertyType()
        {
            return "Commercial Lot";
        }

        public override string GetDetails()
        {
            return base.GetDetails() +
                   $" | Lot Area: {_lotArea} sqm | Zoning: {_zoning}";
        }
    }

    public class Inquiry
    {
        private int _inquiryId;
        private int _propertyId;
        private int _clientId;
        private int _agentId;
        private DateTime _inquiryDate;
        private string _notes;
        private string _status;

        public int InquiryId       { get { return _inquiryId; }    set { _inquiryId = value; } }
        public int PropertyId      { get { return _propertyId; }   set { _propertyId = value; } }
        public int ClientId        { get { return _clientId; }     set { _clientId = value; } }
        public int AgentId         { get { return _agentId; }      set { _agentId = value; } }
        public DateTime InquiryDate { get { return _inquiryDate; } set { _inquiryDate = value; } }
        public string Notes        { get { return _notes; }        set { _notes = value; } }
        public string Status        { get { return _status; }        set { _status = value; } }

        public Inquiry(int id, int propertyId, int clientId, int agentId, string notes)
        {
            _inquiryId   = id;
            _propertyId  = propertyId;
            _clientId    = clientId;
            _agentId     = agentId;
            _inquiryDate = DateTime.Now;
            _notes       = notes;
            _status      = "New";
        }

        public void RecordInquiry()
        {
            Console.WriteLine($"Inquiry #{_inquiryId} recorded on {_inquiryDate:MM/dd/yyyy}");
            Console.WriteLine($"Notes: {_notes}");
        }
    }

    public class Transaction
    {
        public enum DealTypeEnum { Sale, Rental }

        private int _transactionId;
        private int _propertyId;
        private int _clientId;
        private int _agentId;
        private DealTypeEnum _dealType;
        private decimal _amount;
        private DateTime _transactionDate;

        public int TransactionId       { get { return _transactionId; }   set { _transactionId = value; } }
        public int PropertyId          { get { return _propertyId; }      set { _propertyId = value; } }
        public int ClientId            { get { return _clientId; }        set { _clientId = value; } }
        public int AgentId             { get { return _agentId; }         set { _agentId = value; } }
        public DealTypeEnum DealType   { get { return _dealType; }        set { _dealType = value; } }
        public decimal Amount          { get { return _amount; }          set { _amount = value; } }
        public DateTime TransactionDate { get { return _transactionDate; } set { _transactionDate = value; } }

        public Transaction(int id, int propertyId, int clientId, int agentId,
                           DealTypeEnum dealType, decimal amount)
        {
            _transactionId   = id;
            _propertyId      = propertyId;
            _clientId        = clientId;
            _agentId         = agentId;
            _dealType        = dealType;
            _amount          = amount;
            _transactionDate = DateTime.Now;
        }

        public void ProcessDeal(Property property)
        {
            if (_dealType == DealTypeEnum.Sale)
                property.UpdateStatus(Property.StatusEnum.Sold);
            else
                property.UpdateStatus(Property.StatusEnum.Rented);

            Console.WriteLine($"Transaction #{_transactionId} processed.");
            Console.WriteLine($"Deal Type: {_dealType} | Amount: ₱{_amount:N0}");
            Console.WriteLine($"Date: {_transactionDate:MM/dd/yyyy}");
        }

        public string GetSummary()
        {
            return $"TXN #{_transactionId} | {_dealType} | ₱{_amount:N0} | {_transactionDate:MM/dd/yyyy}";
        }
    }

    public class User
    {
        public enum RoleEnum { Admin, Agent, User }

        private int _userId;
        private string _username;
        private string _password;
        private RoleEnum _role;

        public int UserId       { get { return _userId; }    set { _userId = value; } }
        public string Username  { get { return _username; }  set { _username = value; } }
        public string Password  { get { return _password; }  set { _password = value; } }
        public RoleEnum Role    { get { return _role; }      set { _role = value; } }

        public User(int id, string username, string password, RoleEnum role)
        {
            _userId   = id;
            _username = username;
            _password = password;
            _role     = role;
        }

        public bool Login(string username, string password)
        {
            if (_username == username && _password == password)
            {
                Console.WriteLine($"User '{_username}' logged in as {_role}.");
                return true;
            }
            Console.WriteLine("Invalid username or password.");
            return false;
        }

        public void Logout()
        {
            Console.WriteLine($"User '{_username}' has logged out.");
        }

        public bool HasAdminAccess()
        {
            return _role == RoleEnum.Admin;
        }
    }

    public class PropertyManager
    {
        private List<Property> _properties;
        private List<Agent> _agents;
        private List<Client> _clients;
        private List<Transaction> _transactions;
        private List<Inquiry> _inquiries;

        public List<Property> Properties { get { return _properties; } }
        public List<Agent> Agents { get { return _agents; } }
        public List<Client> Clients { get { return _clients; } }
        public List<Transaction> Transactions { get { return _transactions; } }
        public List<Inquiry> Inquiries { get { return _inquiries; } }

        public PropertyManager()
        {
            _properties = new List<Property>();
            _agents = new List<Agent>();
            _clients = new List<Client>();
            _transactions = new List<Transaction>();
            _inquiries = new List<Inquiry>();
        }
        public void AddProperty(Property property)
        {
            _properties.Add(property);
        }

        public void UpdateProperty(Property property)
        {
            Property? existing = _properties.Find(p => p.PropertyId == property.PropertyId);
            if (existing != null)
            {
                existing.Title = property.Title;
                existing.Location = property.Location;
                existing.Price = property.Price;
                existing.Status = property.Status;
            }
        }

        public void DeleteProperty(int propertyId)
        {
            Property? property = _properties.Find(p => p.PropertyId == propertyId);
            if (property != null)
            {
                _properties.Remove(property);
            }
        }

        public List<Property> GetPropertiesByAgent(int agentId)
        {
            return _properties.FindAll(p => p.AgentId == agentId);
        }

        public List<Property> GetPropertiesByStatus(Property.StatusEnum status)
        {
            return _properties.FindAll(p => p.Status == status);
        }

        public void AddAgent(Agent agent)
        {
            _agents.Add(agent);
        }

        public Agent? GetAgentById(int agentId)
        {
            return _agents.Find(a => a.PersonId == agentId);
        }

        public void AddClient(Client client)
        {
            _clients.Add(client);
        }
        public void AddTransaction(Transaction transaction)
        {
            _transactions.Add(transaction);
        }

        public int GetTotalSales()
        {
            int total = 0;
            foreach (Transaction t in _transactions)
            {
                if (t.DealType == Transaction.DealTypeEnum.Sale)
                    total++;
            }
            return total;
        }

        public decimal GetTotalRevenue()
        {
            decimal total = 0;
            foreach (Transaction t in _transactions)
            {
                total += t.Amount;
            }
            return total;
        }
    }
}
