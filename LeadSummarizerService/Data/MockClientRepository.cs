using LeadSummarizerService.Models;

namespace LeadSummarizerService.Data;

/// <summary>
/// Mock repository that simulates SQL Server data for testing
/// without requiring actual database access
/// </summary>
public interface IMockDataProvider
{
    Task<ClientProfile?> GetClientProfileAsync(int clientId, int lookbackMonths);
    Task<List<ClientProfile>> GetAllClientProfilesAsync(int lookbackMonths);
}

public class MockClientRepository : IClientRepository, IMockDataProvider
{
    private readonly List<ClientData> _clients;
    private readonly List<ClientAction> _actions;

    public MockClientRepository()
    {
        _clients = GenerateMockClients();
        _actions = GenerateMockActions();
    }

    public async Task<ClientProfile?> GetClientProfileAsync(int clientId, int lookbackMonths)
    {
        var client = await GetClientByIdAsync(clientId);
        if (client == null)
            return null;

        var actions = await GetClientActionsAsync(clientId, lookbackMonths);

        return new ClientProfile
        {
            Client = client,
            Actions = actions,
            AnalysisDate = DateTime.UtcNow
        };
    }

    public async Task<List<ClientProfile>> GetAllClientProfilesAsync(int lookbackMonths)
    {
        var profiles = new List<ClientProfile>();

        foreach (var client in _clients)
        {
            var actions = await GetClientActionsAsync(client.ClientId, lookbackMonths);
            profiles.Add(new ClientProfile
            {
                Client = client,
                Actions = actions,
                AnalysisDate = DateTime.UtcNow
            });
        }

        return profiles;
    }

    public async Task<ClientData?> GetClientByIdAsync(int clientId)
    {
        return await Task.FromResult(_clients.FirstOrDefault(c => c.ClientId == clientId));
    }

    public async Task<List<ClientAction>> GetClientActionsAsync(int clientId, int lookbackMonths)
    {
        var cutoffDate = DateTime.UtcNow.AddMonths(-lookbackMonths);

        var actions = _actions
            .Where(a => a.ClientId == clientId && a.ActionDate >= cutoffDate)
            .OrderByDescending(a => a.ActionDate)
            .ToList();

        return await Task.FromResult(actions);
    }

    /// <summary>
    /// Generate realistic mock client data for testing
    /// </summary>
    private List<ClientData> GenerateMockClients()
    {
        return new List<ClientData>
        {
            new ClientData
            {
                ClientId = 1,
                ClientName = "John Smith",
                Email = "john.smith@techcorp.com",
                Phone = "555-0101",
                Company = "Tech Solutions Inc",
                CurrentStatus = "Active",
                CreatedDate = DateTime.UtcNow.AddMonths(-4),
                LastUpdated = DateTime.UtcNow.AddDays(-5),
                EstimatedValue = 75000,
                Industry = "Technology"
            },
            new ClientData
            {
                ClientId = 2,
                ClientName = "Sarah Johnson",
                Email = "sarah.j@globalent.com",
                Phone = "555-0102",
                Company = "Global Enterprises",
                CurrentStatus = "In Progress",
                CreatedDate = DateTime.UtcNow.AddMonths(-3),
                LastUpdated = DateTime.UtcNow.AddDays(-2),
                EstimatedValue = 150000,
                Industry = "Consulting"
            },
            new ClientData
            {
                ClientId = 3,
                ClientName = "Michael Chen",
                Email = "mchen@innovationlabs.com",
                Phone = "555-0103",
                Company = "Innovation Labs",
                CurrentStatus = "Proposal Sent",
                CreatedDate = DateTime.UtcNow.AddMonths(-2),
                LastUpdated = DateTime.UtcNow.AddDays(-1),
                EstimatedValue = 100000,
                Industry = "Software"
            },
            new ClientData
            {
                ClientId = 4,
                ClientName = "Emily Davis",
                Email = "emily.davis@marketleaders.com",
                Phone = "555-0104",
                Company = "Market Leaders Corp",
                CurrentStatus = "Cold",
                CreatedDate = DateTime.UtcNow.AddMonths(-5),
                LastUpdated = DateTime.UtcNow.AddMonths(-2),
                EstimatedValue = 50000,
                Industry = "Manufacturing"
            },
            new ClientData
            {
                ClientId = 5,
                ClientName = "Robert Wilson",
                Email = "rwilson@futureventures.com",
                Phone = "555-0105",
                Company = "Future Ventures",
                CurrentStatus = "Negotiation",
                CreatedDate = DateTime.UtcNow.AddMonths(-1),
                LastUpdated = DateTime.UtcNow.AddDays(-3),
                EstimatedValue = 200000,
                Industry = "Fintech"
            }
        };
    }

    /// <summary>
    /// Generate realistic mock action history for testing
    /// </summary>
    private List<ClientAction> GenerateMockActions()
    {
        return new List<ClientAction>
        {
            // John Smith's actions
            new ClientAction { ActionId = 1, ClientId = 1, ActionTypeId = 1, ActionName = "Email Sent", ActionDate = DateTime.UtcNow.AddDays(-120), Notes = "Initial outreach email", Status = "Sent", Value = null },
            new ClientAction { ActionId = 2, ClientId = 1, ActionTypeId = 2, ActionName = "Call", ActionDate = DateTime.UtcNow.AddDays(-110), Notes = "First call - discussed needs and budget", Status = "Completed", Value = null },
            new ClientAction { ActionId = 3, ClientId = 1, ActionTypeId = 5, ActionName = "Demo", ActionDate = DateTime.UtcNow.AddDays(-90), Notes = "Product demo conducted - positive feedback", Status = "Completed", Value = null },
            new ClientAction { ActionId = 4, ClientId = 1, ActionTypeId = 4, ActionName = "Quote Provided", ActionDate = DateTime.UtcNow.AddDays(-75), Notes = "Quote provided at $75k annual", Status = "Pending", Value = 75000 },
            new ClientAction { ActionId = 5, ClientId = 1, ActionTypeId = 3, ActionName = "Meeting", ActionDate = DateTime.UtcNow.AddDays(-45), Notes = "Follow-up meeting with stakeholders", Status = "Completed", Value = null },
            new ClientAction { ActionId = 6, ClientId = 1, ActionTypeId = 1, ActionName = "Email Sent", ActionDate = DateTime.UtcNow.AddDays(-20), Notes = "Sent additional case studies and ROI analysis", Status = "Sent", Value = null },

            // Sarah Johnson's actions
            new ClientAction { ActionId = 7, ClientId = 2, ActionTypeId = 1, ActionName = "Email Sent", ActionDate = DateTime.UtcNow.AddDays(-95), Notes = "Introduction email with value proposition", Status = "Sent", Value = null },
            new ClientAction { ActionId = 8, ClientId = 2, ActionTypeId = 2, ActionName = "Call", ActionDate = DateTime.UtcNow.AddDays(-85), Notes = "Discovery call - detailed requirements gathered", Status = "Completed", Value = null },
            new ClientAction { ActionId = 9, ClientId = 2, ActionTypeId = 6, ActionName = "Proposal", ActionDate = DateTime.UtcNow.AddDays(-60), Notes = "Proposal presented in meeting", Status = "Presented", Value = 150000 },
            new ClientAction { ActionId = 10, ClientId = 2, ActionTypeId = 3, ActionName = "Meeting", ActionDate = DateTime.UtcNow.AddDays(-40), Notes = "Negotiation meeting - discussing terms", Status = "Completed", Value = null },
            new ClientAction { ActionId = 11, ClientId = 2, ActionTypeId = 1, ActionName = "Email Sent", ActionDate = DateTime.UtcNow.AddDays(-15), Notes = "Sent revised proposal with adjusted pricing", Status = "Sent", Value = null },

            // Michael Chen's actions
            new ClientAction { ActionId = 12, ClientId = 3, ActionTypeId = 1, ActionName = "Email Sent", ActionDate = DateTime.UtcNow.AddDays(-80), Notes = "Cold outreach - personalized message", Status = "Sent", Value = null },
            new ClientAction { ActionId = 13, ClientId = 3, ActionTypeId = 2, ActionName = "Call", ActionDate = DateTime.UtcNow.AddDays(-70), Notes = "Quick call - showed interest", Status = "Completed", Value = null },
            new ClientAction { ActionId = 14, ClientId = 3, ActionTypeId = 5, ActionName = "Demo", ActionDate = DateTime.UtcNow.AddDays(-50), Notes = "Full product walkthrough - very engaged", Status = "Completed", Value = null },
            new ClientAction { ActionId = 15, ClientId = 3, ActionTypeId = 6, ActionName = "Proposal", ActionDate = DateTime.UtcNow.AddDays(-30), Notes = "Formal proposal sent", Status = "Sent", Value = 100000 },
            new ClientAction { ActionId = 16, ClientId = 3, ActionTypeId = 1, ActionName = "Email Sent", ActionDate = DateTime.UtcNow.AddDays(-10), Notes = "Sent technical specifications and implementation timeline", Status = "Sent", Value = null },

            // Emily Davis's actions (Cold lead)
            new ClientAction { ActionId = 17, ClientId = 4, ActionTypeId = 1, ActionName = "Email Sent", ActionDate = DateTime.UtcNow.AddDays(-150), Notes = "Initial email - no response", Status = "Sent", Value = null },
            new ClientAction { ActionId = 18, ClientId = 4, ActionTypeId = 2, ActionName = "Call", ActionDate = DateTime.UtcNow.AddDays(-120), Notes = "Left voicemail - not returned", Status = "Left message", Value = null },
            new ClientAction { ActionId = 19, ClientId = 4, ActionTypeId = 1, ActionName = "Email Sent", ActionDate = DateTime.UtcNow.AddDays(-90), Notes = "Follow-up email attempt", Status = "Sent", Value = null },

            // Robert Wilson's actions (Negotiation phase)
            new ClientAction { ActionId = 20, ClientId = 5, ActionTypeId = 1, ActionName = "Email Sent", ActionDate = DateTime.UtcNow.AddDays(-120), Notes = "Inbound inquiry response", Status = "Received", Value = null },
            new ClientAction { ActionId = 21, ClientId = 5, ActionTypeId = 2, ActionName = "Call", ActionDate = DateTime.UtcNow.AddDays(-110), Notes = "Initial consultation with decision maker", Status = "Completed", Value = null },
            new ClientAction { ActionId = 22, ClientId = 5, ActionTypeId = 5, ActionName = "Demo", ActionDate = DateTime.UtcNow.AddDays(-85), Notes = "Full platform demo - very interested", Status = "Completed", Value = null },
            new ClientAction { ActionId = 23, ClientId = 5, ActionTypeId = 6, ActionName = "Proposal", ActionDate = DateTime.UtcNow.AddDays(-60), Notes = "Proposal submitted with enterprise features", Status = "Submitted", Value = 200000 },
            new ClientAction { ActionId = 24, ClientId = 5, ActionTypeId = 3, ActionName = "Meeting", ActionDate = DateTime.UtcNow.AddDays(-30), Notes = "Price negotiation - discussing volume discounts", Status = "Completed", Value = null },
            new ClientAction { ActionId = 25, ClientId = 5, ActionTypeId = 7, ActionName = "Contract Sent", ActionDate = DateTime.UtcNow.AddDays(-5), Notes = "Sent contract for review and signature", Status = "Sent", Value = 200000 }
        };
    }
}
