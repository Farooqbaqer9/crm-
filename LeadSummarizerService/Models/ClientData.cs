namespace LeadSummarizerService.Models;

/// <summary>
/// Represents the current status and details of a lead/client
/// </summary>
public class ClientData
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string CurrentStatus { get; set; } = string.Empty; // e.g., "Active", "Cold", "Converted"
    public DateTime CreatedDate { get; set; }
    public DateTime LastUpdated { get; set; }
    public int? EstimatedValue { get; set; }
    public string? Industry { get; set; }
}
