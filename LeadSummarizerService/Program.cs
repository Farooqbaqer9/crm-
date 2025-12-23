using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LeadSummarizerService;
using LeadSummarizerService.Services;

// Build configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

// Check if user wants to use mock data (default: true if no DB connection available)
bool useMockData = true;
var connectionString = configuration.GetConnectionString("DefaultConnection");

// If connection string exists and is not a placeholder, offer choice
if (!string.IsNullOrEmpty(connectionString) && !connectionString.Contains("YOUR_"))
{
    Console.WriteLine("\n🔄 Database connection found. Use it or test with mock data?");
    Console.WriteLine("1. Use real database (configured in appsettings.json)");
    Console.WriteLine("2. Use mock data (for testing without database) [Default]");
    Console.Write("\nEnter your choice (1-2, default 2): ");
    var dbChoice = Console.ReadLine();
    useMockData = dbChoice != "1";
}
else
{
    Console.WriteLine("\n📝 No database configured. Using mock data for testing...");
}

// Setup dependency injection
var services = new ServiceCollection();
services.AddLeadSummarizerServices(configuration, useMockData);
var serviceProvider = services.BuildServiceProvider();

try
{
    var summarizationService = serviceProvider.GetRequiredService<ILeadSummarizationService>();

    Console.WriteLine("\n=== Lead Management Summarization Service ===\n");
    Console.WriteLine("Options:");
    Console.WriteLine("1. Summarize a specific lead (by ID)");
    Console.WriteLine("2. Summarize all leads");
    Console.WriteLine("3. Exit");
    Console.Write("\nEnter your choice (1-3): ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter Client ID: ");
            if (int.TryParse(Console.ReadLine(), out var clientId))
            {
                Console.WriteLine("\nGenerating summary...\n");
                var summary = await summarizationService.SummarizeLeadAsync(clientId);
                DisplaySummary(summary);
            }
            else
            {
                Console.WriteLine("Invalid client ID");
            }
            break;

        case "2":
            Console.WriteLine("\nGenerating summaries for all leads...\n");
            var summaries = await summarizationService.SummarizeAllLeadsAsync();
            if (summaries.Count == 0)
            {
                Console.WriteLine("No leads found in the database.");
            }
            else
            {
                Console.WriteLine($"Generated {summaries.Count} summaries:\n");
                foreach (var summary in summaries)
                {
                    DisplaySummary(summary);
                    Console.WriteLine("\n" + new string('-', 80) + "\n");
                }
            }
            break;

        case "3":
            Console.WriteLine("Exiting...");
            return;

        default:
            Console.WriteLine("Invalid choice");
            break;
    }
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
    if (ex.InnerException != null)
        Console.WriteLine($"📋 Details: {ex.InnerException.Message}");
}

void DisplaySummary(LeadSummarizerService.Models.LeadSummary summary)
{
    Console.WriteLine($"Lead Summary - {summary.ClientName} (ID: {summary.ClientId})");
    Console.WriteLine(new string('=', 80));
    Console.WriteLine($"Generated: {summary.GeneratedAt:yyyy-MM-dd HH:mm:ss}\n");

    if (!string.IsNullOrEmpty(summary.CurrentStatusAnalysis))
    {
        Console.WriteLine("📊 CURRENT STATUS ANALYSIS:");
        Console.WriteLine(summary.CurrentStatusAnalysis);
        Console.WriteLine();
    }

    if (!string.IsNullOrEmpty(summary.BehaviorAnalysis))
    {
        Console.WriteLine("📈 BEHAVIOR ANALYSIS:");
        Console.WriteLine(summary.BehaviorAnalysis);
        Console.WriteLine();
    }

    Console.WriteLine($"⚠️  RISK LEVEL: {summary.RiskLevel}");

    if (summary.EstimatedCloseDate.HasValue)
    {
        Console.WriteLine($"⏱️  ESTIMATED CLOSE DATE: {summary.EstimatedCloseDate} days");
    }

    if (!string.IsNullOrEmpty(summary.RecommendedNextSteps))
    {
        Console.WriteLine("\n✅ RECOMMENDED NEXT STEPS:");
        Console.WriteLine(summary.RecommendedNextSteps);
    }
}
