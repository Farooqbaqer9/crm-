namespace LeadSummarizerService.Models;

/// <summary>
/// Represents a single action/interaction performed on a lead
/// </summary>
public class ClientAction
{
    public int ActionId { get; set; }
    public int ClientId { get; set; }
    public int ActionTypeId { get; set; }
    public string ActionName { get; set; } = string.Empty;
    public DateTime ActionDate { get; set; }
    public string? Notes { get; set; }
    public string? Status { get; set; }
    public decimal? Value { get; set; }
}
