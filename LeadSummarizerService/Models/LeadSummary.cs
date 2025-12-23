namespace LeadSummarizerService.Models;

/// <summary>
/// AI-generated summary and recommendations for a lead
/// </summary>
public class LeadSummary
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string CurrentStatusAnalysis { get; set; } = string.Empty;
    public string BehaviorAnalysis { get; set; } = string.Empty;
    public string RecommendedNextSteps { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = "Medium"; // High, Medium, Low
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public int? EstimatedCloseDate { get; set; } // Days until potential close
}
