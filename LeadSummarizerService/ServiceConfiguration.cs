using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LeadSummarizerService.Data;
using LeadSummarizerService.Services;

namespace LeadSummarizerService;

/// <summary>
/// Configures dependency injection for the application
/// </summary>
public static class ServiceConfiguration
{
    public static IServiceCollection AddLeadSummarizerServices(
        this IServiceCollection services, 
        IConfiguration configuration,
        bool useMockData = false)
    {
        // Add configuration
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var geminiConfig = configuration.GetSection("GeminiApi");
        var apiKey = geminiConfig["ApiKey"];
        var endpoint = geminiConfig["Endpoint"];
        var timeoutSeconds = int.TryParse(geminiConfig["TimeoutSeconds"], out var timeout) ? timeout : 30;
        var lookbackMonths = int.TryParse(configuration["SummarizationSettings:LookbackMonths"], out var months) ? months : 6;

        // If using mock data, allow missing connection string
        if (!useMockData)
        {
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("DefaultConnection string is missing in appsettings.json. Set UseMockData=true to test without database.");
        }

        // Validate API key
        if (string.IsNullOrEmpty(apiKey) || apiKey.Contains("YOUR_GEMINI_API_KEY"))
            throw new InvalidOperationException("Gemini API Key is missing in appsettings.json");

        // Register HttpClient
        services.AddHttpClient<IGeminiClient, GeminiClient>((serviceProvider, client) =>
        {
            client.DefaultRequestHeaders.Add("User-Agent", "LeadSummarizerService/1.0");
        });

        // Register repository based on mock flag
        if (useMockData)
        {
            Console.WriteLine("⚠️  Using MOCK data (no database required)");
            services.AddScoped<IClientRepository, MockClientRepository>();
        }
        else
        {
            services.AddScoped<IClientRepository>(sp =>
                new ClientRepository(connectionString));
        }

        // Register services
        services.AddScoped<IGeminiClient>(sp =>
        {
            var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient(nameof(GeminiClient));
            return new GeminiClient(httpClient, apiKey, endpoint, timeoutSeconds);
        });

        services.AddScoped<ILeadSummarizationService>(sp =>
            new LeadSummarizationService(
                sp.GetRequiredService<IClientRepository>(),
                sp.GetRequiredService<IGeminiClient>(),
                lookbackMonths
            ));

        return services;
    }
}
