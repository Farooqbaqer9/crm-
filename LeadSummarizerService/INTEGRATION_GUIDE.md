# Integration Guide - Adding Lead Summarization to Your App

This guide shows how to integrate the Lead Summarization Service into your existing C# application.

## Option 1: Direct Service Integration (Fastest)

### Step 1: Add Reference
If in the same solution, add project reference:
```bash
dotnet add reference ../LeadSummarizerService/LeadSummarizerService.csproj
```

Or copy `LeadSummarizerService` as a NuGet package (advanced).

### Step 2: Register in Startup

In your `Program.cs` or `Startup.cs`:

```csharp
using LeadSummarizerService;

// ... other configuration ...

// Add Lead Summarization Services
var configuration = app.Configuration; // Your IConfiguration
services.AddLeadSummarizerServices(configuration);
```

### Step 3: Use in Your Service

```csharp
using LeadSummarizerService.Services;

public class YourService
{
    private readonly ILeadSummarizationService _summarizationService;

    public YourService(ILeadSummarizationService summarizationService)
    {
        _summarizationService = summarizationService;
    }

    public async Task ProcessLead(int clientId)
    {
        var summary = await _summarizationService.SummarizeLeadAsync(clientId);
        
        // Use the summary
        Console.WriteLine($"Risk Level: {summary.RiskLevel}");
        Console.WriteLine($"Recommendations: {summary.RecommendedNextSteps}");
    }
}
```

---

## Option 2: ASP.NET Core API Endpoint

### Create Controller

```csharp
using Microsoft.AspNetCore.Mvc;
using LeadSummarizerService.Services;

namespace YourApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeadSummaryController : ControllerBase
    {
        private readonly ILeadSummarizationService _service;

        public LeadSummaryController(ILeadSummarizationService service)
        {
            _service = service;
        }

        /// <summary>
        /// Get AI-generated summary for a specific lead
        /// </summary>
        [HttpGet("{clientId}")]
        [ProducesResponseType(typeof(LeadSummary), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLeadSummary(int clientId)
        {
            try
            {
                var summary = await _service.SummarizeLeadAsync(clientId);
                return Ok(summary);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Get AI-generated summaries for all leads
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<LeadSummary>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllLeadSummaries()
        {
            var summaries = await _service.SummarizeAllLeadsAsync();
            return Ok(summaries);
        }

        /// <summary>
        /// Batch generate summaries (async background job)
        /// </summary>
        [HttpPost("batch")]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        public async Task<IActionResult> GenerateSummariesBatch()
        {
            // Start background task
            _ = Task.Run(async () =>
            {
                var summaries = await _service.SummarizeAllLeadsAsync();
                // Save to cache, database, or send notifications
                await SaveSummaries(summaries);
            });

            return Accepted();
        }

        private async Task SaveSummaries(List<LeadSummary> summaries)
        {
            // TODO: Implement saving logic
            // Save to database, cache, or send via notifications
        }
    }
}
```

### Usage Examples

```bash
# Get summary for lead with ID 1
GET /api/leadsummary/1

# Get all summaries
GET /api/leadsummary

# Start batch generation
POST /api/leadsummary/batch
```

---

## Option 3: Background Service / Scheduled Job

### Using Hangfire (Recommended)

```csharp
using Hangfire;
using LeadSummarizerService.Services;

// In Program.cs
services.AddHangfire(config => config.UseSqlServerStorage("YourConnectionString"));
services.AddHangfireServer();
services.AddLeadSummarizerServices(configuration);

// Schedule recurring job
RecurringJob.AddOrUpdate<ILeadSummarizationService>(
    "summarize-all-leads",
    service => service.SummarizeAllLeadsAsync(),
    Cron.Daily(9, 0) // Run daily at 9 AM
);
```

### Using System.Threading.Timer

```csharp
using LeadSummarizerService.Services;

public class LeadSummarizerBackgroundService : BackgroundService
{
    private readonly ILeadSummarizationService _service;
    private readonly ILogger<LeadSummarizerBackgroundService> _logger;
    private Timer? _timer;

    public LeadSummarizerBackgroundService(
        ILeadSummarizationService service,
        ILogger<LeadSummarizerBackgroundService> logger)
    {
        _service = service;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _timer = new Timer(
            async _ => await DoWork(stoppingToken),
            null,
            TimeSpan.Zero,
            TimeSpan.FromHours(1) // Run every hour
        );

        await Task.CompletedTask;
    }

    private async Task DoWork(CancellationToken stoppingToken)
    {
        try
        {
            _logger.LogInformation("Starting lead summarization...");
            var summaries = await _service.SummarizeAllLeadsAsync();
            _logger.LogInformation($"Generated {summaries.Count} summaries");

            // TODO: Save or process summaries
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during lead summarization");
        }
    }

    public override async Task StopAsync(CancellationToken stoppingToken)
    {
        _timer?.Dispose();
        await base.StopAsync(stoppingToken);
    }
}

// Register in Program.cs
services.AddHostedService<LeadSummarizerBackgroundService>();
services.AddLeadSummarizerServices(configuration);
```

---

## Option 4: Webhook/Event Handler

### Subscribe to Lead Updates

```csharp
using LeadSummarizerService.Services;

public class LeadUpdatedEventHandler
{
    private readonly ILeadSummarizationService _service;
    private readonly ILogger<LeadUpdatedEventHandler> _logger;

    public LeadUpdatedEventHandler(
        ILeadSummarizationService service,
        ILogger<LeadUpdatedEventHandler> logger)
    {
        _service = service;
        _logger = logger;
    }

    // Call this when a lead is updated
    public async Task OnLeadUpdated(int clientId)
    {
        try
        {
            var summary = await _service.SummarizeLeadAsync(clientId);
            
            // Send notification
            await SendNotification(clientId, summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to summarize lead {clientId}");
        }
    }

    private async Task SendNotification(int clientId, LeadSummary summary)
    {
        // TODO: Send to Slack, Teams, email, etc.
        _logger.LogInformation($"Sent summary notification for lead {clientId}");
    }
}

// Usage in your lead update handler
public class LeadService
{
    private readonly LeadUpdatedEventHandler _summaryHandler;

    public LeadService(LeadUpdatedEventHandler summaryHandler)
    {
        _summaryHandler = summaryHandler;
    }

    public async Task UpdateLead(int clientId, LeadData data)
    {
        // Update lead...
        
        // Trigger AI summarization
        await _summaryHandler.OnLeadUpdated(clientId);
    }
}
```

---

## Option 5: Database Storage Integration

### Save Summaries to Database

```csharp
public class SummaryRepository
{
    private readonly string _connectionString;

    public SummaryRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task SaveSummaryAsync(LeadSummary summary)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            var query = @"
                INSERT INTO LeadSummaries 
                (ClientId, CurrentStatusAnalysis, BehaviorAnalysis, 
                 RecommendedNextSteps, RiskLevel, EstimatedCloseDate, GeneratedAt)
                VALUES 
                (@ClientId, @CurrentStatusAnalysis, @BehaviorAnalysis, 
                 @RecommendedNextSteps, @RiskLevel, @EstimatedCloseDate, @GeneratedAt)";

            await connection.ExecuteAsync(query, summary);
        }
    }

    public async Task<LeadSummary?> GetLatestSummaryAsync(int clientId)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            var query = @"
                SELECT TOP 1 * FROM LeadSummaries 
                WHERE ClientId = @ClientId 
                ORDER BY GeneratedAt DESC";

            return await connection.QueryFirstOrDefaultAsync<LeadSummary>(
                query, 
                new { ClientId = clientId }
            );
        }
    }
}

// SQL Script to create table
var sqlScript = @"
CREATE TABLE LeadSummaries (
    SummaryId INT PRIMARY KEY IDENTITY(1,1),
    ClientId INT NOT NULL,
    CurrentStatusAnalysis NVARCHAR(MAX),
    BehaviorAnalysis NVARCHAR(MAX),
    RecommendedNextSteps NVARCHAR(MAX),
    RiskLevel NVARCHAR(50),
    EstimatedCloseDate INT,
    GeneratedAt DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId)
);";
```

---

## Configuration Best Practices

### Environment-Specific Settings

Create separate configuration files:

```
appsettings.json              (committed - template)
appsettings.Development.json  (local only)
appsettings.Production.json   (production only)
```

### Using User Secrets (Development)

```bash
# Initialize secrets
dotnet user-secrets init

# Set API key
dotnet user-secrets set "GeminiApi:ApiKey" "your-actual-key"

# Set connection string
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-connection-string"
```

### Using Environment Variables (Production)

```bash
# Set in your hosting environment
export CONNECTIONSTRINGS__DEFAULTCONNECTION="your-connection-string"
export GEMINIAPI__APIKEY="your-api-key"
```

In C#:
```csharp
var connectionString = Environment.GetEnvironmentVariable("CONNECTIONSTRINGS__DEFAULTCONNECTION");
```

---

## Monitoring & Logging

### Add Logging

```csharp
using Microsoft.Extensions.Logging;

services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.AddDebug();
    builder.AddApplicationInsights(); // For Azure
});
```

### Monitor Performance

```csharp
using System.Diagnostics;

public class MonitoredLeadSummarizationService : ILeadSummarizationService
{
    private readonly ILeadSummarizationService _inner;
    private readonly ILogger<MonitoredLeadSummarizationService> _logger;

    public MonitoredLeadSummarizationService(
        ILeadSummarizationService inner,
        ILogger<MonitoredLeadSummarizationService> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<LeadSummary> SummarizeLeadAsync(int clientId)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var result = await _inner.SummarizeLeadAsync(clientId);
            sw.Stop();
            _logger.LogInformation($"Summarized lead {clientId} in {sw.ElapsedMilliseconds}ms");
            return result;
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, $"Failed to summarize lead {clientId} after {sw.ElapsedMilliseconds}ms");
            throw;
        }
    }

    // ... other methods
}
```

---

## Testing Integration

### Unit Test Example

```csharp
using Xunit;
using Moq;

public class LeadSummarizationTests
{
    [Fact]
    public async Task SummarizeLead_WithValidClient_ReturnsSummary()
    {
        // Arrange
        var mockRepository = new Mock<IClientRepository>();
        var mockGemini = new Mock<IGeminiClient>();

        mockRepository.Setup(x => x.GetClientProfileAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(new ClientProfile { Client = new ClientData { ClientId = 1 } });

        mockGemini.Setup(x => x.GenerateTextAsync(It.IsAny<string>()))
            .ReturnsAsync("Current Status Analysis: ...");

        var service = new LeadSummarizationService(mockRepository.Object, mockGemini.Object);

        // Act
        var result = await service.SummarizeLeadAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ClientId);
    }
}
```

---

## Performance Tips

1. **Batch Processing**: Summarize multiple leads in parallel (with rate limit consideration)
2. **Caching**: Cache recent summaries (they don't change frequently)
3. **Async/Await**: Always use async for I/O operations
4. **Connection Pooling**: SQL Server connection pooling is enabled by default
5. **Index Database**: Add indexes on frequently queried columns

---

## Security Considerations

✅ Never commit `appsettings.json` with real API keys
✅ Use Azure Key Vault or similar for secrets management
✅ Validate all input (Client IDs, parameters)
✅ Log securely (don't log PII)
✅ Use HTTPS for all API endpoints
✅ Implement rate limiting on API endpoints
✅ Add authentication/authorization checks

---

## Next Steps

1. Choose integration approach (most likely Option 1 or 2)
2. Copy necessary files to your project
3. Update `appsettings.json` in your main project
4. Register services in `Program.cs`
5. Add the controller or service class
6. Test with a sample client ID
7. Deploy to production

Need help with any specific integration scenario? Check the README.md for more details.
