namespace LeadSummarizerService.Models;

/// <summary>
/// Combined view of client data with their action history
/// </summary>
public class ClientProfile
{
    public ClientData Client { get; set; } = new();
    public List<ClientAction> Actions { get; set; } = new();
    public DateTime AnalysisDate { get; set; } = DateTime.UtcNow;
}
