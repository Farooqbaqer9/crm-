namespace LeadSummarizerService.Models;

/// <summary>
/// Represents an action type defined in the database
/// </summary>
public class ActionType
{
    public int ActionTypeId { get; set; }
    public string ActionName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? Category { get; set; }
}
