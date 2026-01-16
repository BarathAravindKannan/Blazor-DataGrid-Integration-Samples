namespace DbIntegrationSample.Data;

using Microsoft.Data.SqlClient;
using System;
using System.Data;

public class TicketData
{
    string connectionString = @"Data Source=SYNCLAPN-43362;Initial Catalog = NetworkSupportDB; Integrated Security = True; Connect Timeout = 30; Encrypt=False;Trust Server Certificate=False;Application Intent = ReadWrite; Multi Subnet Failover=False;Command Timeout = 30";
    
    // Public Ticket ID Configuration
    private const string PublicTicketIdPrefix = "NET";
    private const string PublicTicketIdSeparator = "-";
    private const int PublicTicketIdStartNumber = 1001;
    public async Task<List<Tickets>> GetTicketsData()
    {
        string queryString = "SELECT * FROM dbo.Tickets ORDER BY TicketId";
        SqlConnection sqlConnection = new(connectionString);
        sqlConnection.Open();
        SqlCommand sqlCommand = new(queryString, sqlConnection);
        SqlDataAdapter sqlDataAdapter = new(sqlCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        sqlConnection.Close();
        var dataSource = (from DataRow row in dataTable.Rows
                          select new Tickets()
                          {
                              TicketId = Convert.ToInt32(row["TicketID"]),
                              PublicTicketId = row["PublicTicketId"].ToString(),
                              Title = row["Title"].ToString(),
                              Description = row["Description"].ToString(),
                              Category = row["Category"].ToString(),
                              Department = row["Department"].ToString(),
                              Assignee = row["Assignee"].ToString(),
                              CreatedBy = row["CreatedBy"].ToString(),
                              Status = row["Status"].ToString(),
                              Priority = row["Priority"].ToString(),
                              ResponseDue = row["ResponseDue"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["ResponseDue"]),
                              DueDate = row["DueDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["DueDate"]),
                              CreatedAt = row["CreatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["CreatedAt"]),
                              UpdatedAt = row["UpdatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["UpdatedAt"])
                          }).ToList();
        return dataSource;
    }

    private async Task<string> GeneratePublicTicketIdAsync()
    {
        try
        {
            // Get all existing tickets
            var existingTickets = await GetTicketsData();
            
            // Extract the highest number from PublicTicketId
            int maxNumber = existingTickets
                .Where(ticket => !string.IsNullOrEmpty(ticket.PublicTicketId) && ticket.PublicTicketId.StartsWith(PublicTicketIdPrefix))
                .Select(ticket =>
                {
                    // Extract number part after prefix and separator
                    string numberPart = ticket.PublicTicketId.Substring((PublicTicketIdPrefix + PublicTicketIdSeparator).Length);
                    if (int.TryParse(numberPart, out int number))
                        return number;
                    return 0;
                })
                .DefaultIfEmpty(PublicTicketIdStartNumber - 1)
                .Max();
            
            // Generate new PublicTicketId
            int nextNumber = maxNumber + 1;
            string newPublicTicketId = $"{PublicTicketIdPrefix}{PublicTicketIdSeparator}{nextNumber}";
            
            return newPublicTicketId;
        }
        catch
        {
            // Fallback: if any error, start with base number
            return $"{PublicTicketIdPrefix}{PublicTicketIdSeparator}{PublicTicketIdStartNumber}";
        }
    }

    public async Task AddTicketAsync(Tickets Value)
    {
        // Generate PublicTicketId automatically
        string generatedPublicTicketId = await GeneratePublicTicketIdAsync();
        (Value as Tickets).PublicTicketId = generatedPublicTicketId;
        
        //Create query to insert the specific into the database by accessing its properties 
        string query = $"Insert into Tickets(PublicTicketId,Title,Description,Category,Department,Assignee,CreatedBy,Status,Priority,ResponseDue,DueDate,CreatedAt,UpdatedAt) " +
            $"values('{generatedPublicTicketId}','{(Value as Tickets).Title}','{(Value as Tickets).Description}','{(Value as Tickets).Category}','{(Value as Tickets).Department}','{(Value as Tickets).Assignee}','{(Value as Tickets).CreatedBy}','{(Value as Tickets).Status}','{(Value as Tickets).Priority}','{(Value as Tickets).ResponseDue}','{(Value as Tickets).DueDate}','{(Value as Tickets).CreatedAt}','{(Value as Tickets).UpdatedAt}')";
        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        //Execute the SQL Command
        SqlCommand sqlCommand = new SqlCommand(query, connection);
        //Execute this code to reflect the changes into the database
        sqlCommand.ExecuteNonQuery();
        connection.Close();
    }

    public async Task UpdateTicketAsync(Tickets Value)
    {
        //Create query to update the changes into the database by accessing its properties
        string query = $"Update Tickets set PublicTicketId='{(Value as Tickets).PublicTicketId}', Title='{(Value as Tickets).Title}',Description='{(Value as Tickets).Description}',Category='{(Value as Tickets).Category}',Department='{(Value as Tickets).Department}',Assignee='{(Value as Tickets).Assignee}',CreatedBy='{(Value as Tickets).CreatedBy}',Status='{(Value as Tickets).Status}',Priority='{(Value as Tickets).Priority}',ResponseDue='{(Value as Tickets).ResponseDue}',DueDate='{(Value as Tickets).DueDate}',UpdatedAt='{(Value as Tickets).UpdatedAt}' where TicketId='{(Value as Tickets).TicketId}'";
        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        SqlCommand sqlCommand = new SqlCommand(query, connection);
        sqlCommand.ExecuteNonQuery();
        connection.Close();
    }

    public async Task RemoveTicketAsync(int? key)
    {
        //Create query to remove the specific from database by passing the primary key column value.
        string query = $"Delete from Tickets where TicketId={key}";
        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        SqlCommand sqlCommand = new SqlCommand(query, connection);
        sqlCommand.ExecuteNonQuery();
        connection.Close();
    }


    public static readonly List<Tickets> Tickets = new List<Tickets>
    {
        new Tickets
        {
            TicketId = 1,
            PublicTicketId = "TICKET-2026001",
            Title = "No Internet Access - Workstation",
            Description = "User reports complete loss of internet. Cable checked, router restarted, no change. Error: 'No network detected'.",
            Category = "Network Issue",
            Department = "IT Support",
            Assignee = "john.doe",
            CreatedBy = "alice.smith",
            Status = "Open",
            Priority = "High",
            ResponseDue = new DateTime(2026, 1, 14, 10, 0, 0),
            DueDate = new DateTime(2026, 1, 15, 17, 0, 0),
            CreatedAt = new DateTime(2026, 1, 13, 9, 30, 0),
            UpdatedAt = new DateTime(2026, 1, 13, 11, 15, 0)
        },
        new Tickets
        {
            TicketId = 2,
            PublicTicketId = "TICKET-2026002",
            Title = "Slow Wi-Fi in Conference Room",
            Description = "Multiple complaints of slow speeds during meetings. Speed test: ~8 Mbps (expected 200+ Mbps).",
            Category = "Performance",
            Department = "Network Ops",
            Assignee = null, // Unassigned
            CreatedBy = "bob.johnson",
            Status = "WaitingForAgent",
            Priority = "Medium",
            ResponseDue = null,
            DueDate = new DateTime(2026, 1, 16, 12, 0, 0),
            CreatedAt = new DateTime(2026, 1, 13, 11, 45, 0),
            UpdatedAt = null
        },
        new Tickets
        {
            TicketId = 3,
            PublicTicketId = "TICKET-2026003",
            Title = "VPN Connection Failed",
            Description = "Remote employee cannot connect to VPN. Error 403 - authentication failed after password reset.",
            Category = "VPN",
            Department = "IT Security",
            Assignee = "sarah.lee",
            CreatedBy = "david.brown",
            Status = "WaitingForCustomer",
            Priority = "Critical",
            ResponseDue = new DateTime(2026, 1, 13, 15, 0, 0),
            DueDate = new DateTime(2026, 1, 14, 9, 0, 0),
            CreatedAt = new DateTime(2026, 1, 13, 13, 10, 0),
            UpdatedAt = new DateTime(2026, 1, 13, 14, 30, 0)
        },
        new Tickets
        {
            TicketId = 4,
            PublicTicketId = "TICKET-2026004",
            Title = "Network Printer Offline",
            Description = null, // Sometimes no detailed description
            Category = "Hardware",
            Department = "IT Support",
            Assignee = "mike.green",
            CreatedBy = "emily.white",
            Status = "Closed",
            Priority = "Low",
            ResponseDue = null,
            DueDate = null,
            CreatedAt = new DateTime(2026, 1, 10, 16, 0, 0),
            UpdatedAt = new DateTime(2026, 1, 12, 10, 30, 0)
        },
        new Tickets
        {
            TicketId = 5,
            PublicTicketId = "TICKET-2026005",
            Title = "Email Server Intermittent Outage",
            Description = "Emails delayed or not sending for several users since morning.",
            Category = "Server Issue",
            Department = "Network Ops",
            Assignee = "lisa.taylor",
            CreatedBy = "robert.harris",
            Status = "InProgress",
            Priority = "High",
            ResponseDue = new DateTime(2026, 1, 13, 17, 0, 0),
            DueDate = new DateTime(2026, 1, 14, 18, 0, 0),
            CreatedAt = new DateTime(2026, 1, 13, 8, 15, 0),
            UpdatedAt = new DateTime(2026, 1, 13, 12, 45, 0)
        },
        new Tickets
        {
            TicketId = 6,
            PublicTicketId = "TICKET-2026006",
            Title = "Firewall Blocking Legitimate Traffic",
            Description = "New rule appears to block internal application server for finance team.",
            Category = "Security",
            Department = "IT Security",
            Assignee = "sarah.lee",
            CreatedBy = "nancy.wilson",
            Status = "Open",
            Priority = "Critical",
            ResponseDue = new DateTime(2026, 1, 13, 16, 0, 0),
            DueDate = new DateTime(2026, 1, 14, 12, 0, 0),
            CreatedAt = new DateTime(2026, 1, 13, 14, 20, 0),
            UpdatedAt = null
        },
        new Tickets
        {
            TicketId = 7,
            PublicTicketId = "TICKET-2026007",
            Title = "Switch Port Flapping",
            Description = "Network switch in rack 3 showing port flapping alerts in monitoring system.",
            Category = "Connectivity",
            Department = "Infrastructure",
            Assignee = null,
            CreatedBy = "system.monitor",
            Status = "WaitingForAgent",
            Priority = "Medium",
            ResponseDue = null,
            DueDate = new DateTime(2026, 1, 17, 17, 0, 0),
            CreatedAt = new DateTime(2026, 1, 12, 23, 55, 0),
            UpdatedAt = new DateTime(2026, 1, 13, 9, 0, 0)
        },
        new Tickets
        {
            TicketId = 8,
            PublicTicketId = "TICKET-2026008",
            Title = "Guest Wi-Fi Not Working",
            Description = "Visitors unable to connect to Guest-SSID. Password correct but no IP assigned.",
            Category = "Network Issue",
            Department = "IT Support",
            Assignee = "john.doe",
            CreatedBy = "reception.desk",
            Status = "Resolved",
            Priority = "Low",
            ResponseDue = null,
            DueDate = null,
            CreatedAt = new DateTime(2026, 1, 11, 10, 0, 0),
            UpdatedAt = new DateTime(2026, 1, 13, 8, 30, 0)
        }
    };
}
