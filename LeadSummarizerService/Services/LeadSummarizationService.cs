using System.Text;
using LeadSummarizerService.Data;
using LeadSummarizerService.Models;

namespace LeadSummarizerService.Services;

/// <summary>
/// Service that orchestrates lead summarization using AI
/// </summary>
public interface ILeadSummarizationService
{
    Task<LeadSummary> SummarizeLeadAsync(int clientId);
    Task<List<LeadSummary>> SummarizeAllLeadsAsync();
}

public class LeadSummarizationService : ILeadSummarizationService
{
    private readonly IClientRepository _repository;
    private readonly IGeminiClient _geminiClient;
    private readonly int _lookbackMonths;

    public LeadSummarizationService(IClientRepository repository, IGeminiClient geminiClient, int lookbackMonths = 6)
    {
        _repository = repository;
        _geminiClient = geminiClient;
        _lookbackMonths = lookbackMonths;
    }

    public async Task<LeadSummary> SummarizeLeadAsync(int clientId)
    {
        var profile = await _repository.GetClientProfileAsync(clientId, _lookbackMonths);
        if (profile == null)
            throw new InvalidOperationException($"Client with ID {clientId} not found");

        var prompt = BuildPrompt(profile);
        var aiResponse = await _geminiClient.GenerateTextAsync(prompt);
        var summary = ParseAIResponse(aiResponse, profile);

        return summary;
    }

    public async Task<List<LeadSummary>> SummarizeAllLeadsAsync()
    {
        var profiles = await _repository.GetAllClientProfilesAsync(_lookbackMonths);
        var summaries = new List<LeadSummary>();

        foreach (var profile in profiles)
        {
            try
            {
                var prompt = BuildPrompt(profile);
                var aiResponse = await _geminiClient.GenerateTextAsync(prompt);
                var summary = ParseAIResponse(aiResponse, profile);
                summaries.Add(summary);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error summarizing lead {profile.Client.ClientId}: {ex.Message}");
                // Continue with next lead instead of failing completely
            }
        }

        return summaries;
    }

    /// <summary>
    /// Builds a detailed prompt for the AI model based on client profile
    /// </summary>
    private string BuildPrompt(ClientProfile profile)
    {
        var sb = new StringBuilder();

        sb.AppendLine("You are an expert lead management consultant. Analyze the following lead data and provide:");
        sb.AppendLine("1. Current Status Analysis: Brief assessment of the lead's current state");
        sb.AppendLine("2. Behavior Analysis: Pattern analysis from their action history");
        sb.AppendLine("3. Risk Level: High/Medium/Low based on engagement patterns");
        sb.AppendLine("4. Recommended Next Steps: Specific actions to take next");
        sb.AppendLine("5. Estimated Close Date: Days until likely conversion (if applicable)");
        sb.AppendLine();

        sb.AppendLine("LEAD DATA:");
        sb.AppendLine($"Client Name: {profile.Client.ClientName}");
        sb.AppendLine($"Email: {profile.Client.Email}");
        sb.AppendLine($"Company: {profile.Client.Company}");
        sb.AppendLine($"Industry: {profile.Client.Industry}");
        sb.AppendLine($"Current Status: {profile.Client.CurrentStatus}");
        sb.AppendLine($"Estimated Value: ${profile.Client.EstimatedValue ?? 0}");
        sb.AppendLine($"Client Since: {profile.Client.CreatedDate:yyyy-MM-dd}");
        sb.AppendLine($"Last Updated: {profile.Client.LastUpdated:yyyy-MM-dd}");
        sb.AppendLine();

        sb.AppendLine("ACTION HISTORY (Last 6 months, sorted by date):");
        if (profile.Actions.Any())
        {
            foreach (var action in profile.Actions.OrderBy(a => a.ActionDate))
            {
                sb.AppendLine($"  [{action.ActionDate:yyyy-MM-dd}] {action.ActionName}");
                if (!string.IsNullOrEmpty(action.Notes))
                    sb.AppendLine($"    Notes: {action.Notes}");
                if (!string.IsNullOrEmpty(action.Status))
                    sb.AppendLine($"    Status: {action.Status}");
                if (action.Value.HasValue)
                    sb.AppendLine($"    Value: ${action.Value}");
            }
        }
        else
        {
            sb.AppendLine("  No actions recorded in the lookback period.");
        }

        sb.AppendLine();
        sb.AppendLine("Provide concise, actionable insights. Format your response clearly with the sections mentioned above.");

        return sb.ToString();
    }

    /// <summary>
    /// Parses the AI response and extracts structured data
    /// </summary>
    private LeadSummary ParseAIResponse(string aiResponse, ClientProfile profile)
    {
        var summary = new LeadSummary
        {
            ClientId = profile.Client.ClientId,
            ClientName = profile.Client.ClientName,
            GeneratedAt = DateTime.UtcNow
        };

        // Extract sections from the AI response
        var sections = ExtractSections(aiResponse);

        if (sections.TryGetValue("current status analysis", out var currentStatus))
            summary.CurrentStatusAnalysis = currentStatus;

        if (sections.TryGetValue("behavior analysis", out var behaviorAnalysis))
            summary.BehaviorAnalysis = behaviorAnalysis;

        if (sections.TryGetValue("recommended next steps", out var nextSteps))
            summary.RecommendedNextSteps = nextSteps;

        if (sections.TryGetValue("risk level", out var riskLevel))
        {
            var riskText = riskLevel.ToLower();
            summary.RiskLevel = riskText.Contains("high") ? "High" :
                                 riskText.Contains("low") ? "Low" : "Medium";
        }

        if (sections.TryGetValue("estimated close date", out var closeDate))
        {
            if (int.TryParse(ExtractNumbers(closeDate).FirstOrDefault(), out var days))
                summary.EstimatedCloseDate = days;
        }

        return summary;
    }

    /// <summary>
    /// Extracts key sections from the AI response
    /// </summary>
    private Dictionary<string, string> ExtractSections(string response)
    {
        var sections = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var lines = response.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

        var currentSection = "";
        var currentContent = new StringBuilder();

        foreach (var line in lines)
        {
            var lowerLine = line.ToLower();

            if (lowerLine.Contains("current status analysis") || lowerLine.Contains("status analysis"))
            {
                SaveSection(sections, currentSection, currentContent);
                currentSection = "current status analysis";
                currentContent.Clear();
            }
            else if (lowerLine.Contains("behavior analysis"))
            {
                SaveSection(sections, currentSection, currentContent);
                currentSection = "behavior analysis";
                currentContent.Clear();
            }
            else if (lowerLine.Contains("recommended next steps") || lowerLine.Contains("next steps"))
            {
                SaveSection(sections, currentSection, currentContent);
                currentSection = "recommended next steps";
                currentContent.Clear();
            }
            else if (lowerLine.Contains("risk level"))
            {
                SaveSection(sections, currentSection, currentContent);
                currentSection = "risk level";
                currentContent.Clear();
            }
            else if (lowerLine.Contains("estimated close date") || lowerLine.Contains("close date"))
            {
                SaveSection(sections, currentSection, currentContent);
                currentSection = "estimated close date";
                currentContent.Clear();
            }
            else if (!string.IsNullOrEmpty(currentSection))
            {
                currentContent.AppendLine(line);
            }
        }

        SaveSection(sections, currentSection, currentContent);
        return sections;
    }

    private void SaveSection(Dictionary<string, string> sections, string key, StringBuilder content)
    {
        if (!string.IsNullOrEmpty(key))
        {
            var text = content.ToString().Trim();
            if (!string.IsNullOrEmpty(text))
                sections[key] = text;
        }
    }

    private List<string> ExtractNumbers(string text)
    {
        return System.Text.RegularExpressions.Regex.Matches(text, @"\d+")
            .Cast<System.Text.RegularExpressions.Match>()
            .Select(m => m.Value)
            .ToList();
    }
}
