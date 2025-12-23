using System.Data;
using System.Data.SqlClient;
using Dapper;
using LeadSummarizerService.Models;

namespace LeadSummarizerService.Data;

/// <summary>
/// Data repository for querying SQL Server and retrieving client and action data
/// </summary>
public interface IClientRepository
{
    Task<ClientProfile?> GetClientProfileAsync(int clientId, int lookbackMonths);
    Task<List<ClientProfile>> GetAllClientProfilesAsync(int lookbackMonths);
    Task<ClientData?> GetClientByIdAsync(int clientId);
    Task<List<ClientAction>> GetClientActionsAsync(int clientId, int lookbackMonths);
}

public class ClientRepository : IClientRepository
{
    private readonly string _connectionString;

    public ClientRepository(string connectionString)
    {
        _connectionString = connectionString;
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

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Get all clients
            var query = @"SELECT ClientId, ClientName, Email, Phone, Company, CurrentStatus, 
                               CreatedDate, LastUpdated, EstimatedValue, Industry 
                        FROM Clients 
                        ORDER BY LastUpdated DESC";

            var clients = (await connection.QueryAsync<ClientData>(query)).ToList();

            // For each client, get their actions
            foreach (var client in clients)
            {
                var actions = await GetClientActionsAsync(client.ClientId, lookbackMonths);
                profiles.Add(new ClientProfile
                {
                    Client = client,
                    Actions = actions,
                    AnalysisDate = DateTime.UtcNow
                });
            }
        }

        return profiles;
    }

    public async Task<ClientData?> GetClientByIdAsync(int clientId)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            var query = @"SELECT ClientId, ClientName, Email, Phone, Company, CurrentStatus, 
                               CreatedDate, LastUpdated, EstimatedValue, Industry 
                        FROM Clients 
                        WHERE ClientId = @ClientId";

            var client = await connection.QueryFirstOrDefaultAsync<ClientData>(query, new { ClientId = clientId });
            return client;
        }
    }

    public async Task<List<ClientAction>> GetClientActionsAsync(int clientId, int lookbackMonths)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            var cutoffDate = DateTime.UtcNow.AddMonths(-lookbackMonths);

            var query = @"SELECT 
                            ca.ActionId, 
                            ca.ClientId, 
                            ca.ActionTypeId, 
                            at.ActionName,
                            ca.ActionDate, 
                            ca.Notes, 
                            ca.Status, 
                            ca.Value
                         FROM ClientActions ca
                         INNER JOIN ActionTypes at ON ca.ActionTypeId = at.ActionTypeId
                         WHERE ca.ClientId = @ClientId 
                         AND ca.ActionDate >= @CutoffDate
                         ORDER BY ca.ActionDate DESC";

            var actions = (await connection.QueryAsync<ClientAction>(query, new
            {
                ClientId = clientId,
                CutoffDate = cutoffDate
            })).ToList();

            return actions;
        }
    }
}
