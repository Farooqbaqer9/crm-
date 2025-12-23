using System.Text.Json;
using System.Text.Json.Serialization;

namespace LeadSummarizerService.Services;

/// <summary>
/// Client for interacting with Google Gemini API
/// </summary>
public interface IGeminiClient
{
    Task<string> GenerateTextAsync(string prompt);
}

public class GeminiClient : IGeminiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _endpoint;
    private readonly int _timeoutSeconds;

    public GeminiClient(HttpClient httpClient, string apiKey, string endpoint, int timeoutSeconds = 30)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
        _endpoint = endpoint;
        _timeoutSeconds = timeoutSeconds;
    }

    public async Task<string> GenerateTextAsync(string prompt)
    {
        try
        {
            var request = new GeminiRequest
            {
                Contents = new List<GeminiContent>
                {
                    new GeminiContent
                    {
                        Parts = new List<GeminiPart>
                        {
                            new GeminiPart { Text = prompt }
                        }
                    }
                }
            };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(request),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(_timeoutSeconds));
            var url = $"{_endpoint}?key={_apiKey}";

            var response = await _httpClient.PostAsync(url, jsonContent, cts.Token);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync(cts.Token);
            var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseContent);

            if (geminiResponse?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text is string text)
            {
                return text;
            }

            throw new InvalidOperationException("Unexpected response format from Gemini API");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
        {
            // Rate limited - implement exponential backoff
            await Task.Delay(TimeSpan.FromSeconds(2));
            return await GenerateTextAsync(prompt);
        }
        catch (TaskCanceledException)
        {
            throw new InvalidOperationException($"Gemini API request timed out after {_timeoutSeconds} seconds");
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to call Gemini API: {ex.Message}", ex);
        }
    }
}

// Gemini API Request/Response models
public class GeminiRequest
{
    [JsonPropertyName("contents")]
    public List<GeminiContent> Contents { get; set; } = new();
}

public class GeminiContent
{
    [JsonPropertyName("parts")]
    public List<GeminiPart> Parts { get; set; } = new();
}

public class GeminiPart
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}

public class GeminiResponse
{
    [JsonPropertyName("candidates")]
    public List<GeminiCandidate>? Candidates { get; set; }
}

public class GeminiCandidate
{
    [JsonPropertyName("content")]
    public GeminiContent? Content { get; set; }
}
