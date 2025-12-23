# Lead Management Summarization Service

An AI-powered C# service that analyzes lead data stored in SQL Server, combines current status with historical actions/behavior, and generates intelligent summaries with actionable recommendations using Google Gemini API.

## Architecture Overview

```
┌─────────────────────────────────────────────────────────┐
│                   Program.cs (Main Entry)               │
│           Interactive CLI for lead summarization        │
└────────────────────┬────────────────────────────────────┘
                     │
        ┌────────────┴──────────────┐
        ▼                           ▼
┌──────────────────────┐    ┌─────────────────────────┐
│ LeadSummarization    │    │ ServiceConfiguration    │
│ Service              │    │ (Dependency Injection)  │
└────────┬─────────────┘    └─────────────────────────┘
         │
    ┌────┴──────┐
    ▼           ▼
┌────────────────────────┐    ┌─────────────────────┐
│ ClientRepository       │    │ GeminiClient        │
│ (SQL Server queries)   │    │ (AI API calls)      │
└────────────────────────┘    └─────────────────────┘
    ▼
┌────────────────────────┐
│ SQL Server Database    │
│ - Clients table        │
│ - ClientActions table  │
│ - ActionTypes table    │
└────────────────────────┘
```

## Project Structure

```
LeadSummarizerService/
├── Models/
│   ├── ActionType.cs          # Action type definition
│   ├── ClientAction.cs        # Individual action/interaction
│   ├── ClientData.cs          # Lead/client information
│   ├── ClientProfile.cs       # Combined client + actions
│   └── LeadSummary.cs         # AI-generated summary output
├── Data/
│   └── ClientRepository.cs    # SQL Server data access layer
├── Services/
│   ├── GeminiClient.cs        # Google Gemini API wrapper
│   └── LeadSummarizationService.cs  # Orchestration & AI integration
├── Program.cs                 # Application entry point
├── ServiceConfiguration.cs    # Dependency injection setup
├── LeadSummarizerService.csproj  # Project file
└── appsettings.json          # Configuration file
```

## Prerequisites

1. **SQL Server Database** with the following tables:
   - `Clients` - Lead/client master data
   - `ClientActions` - Historical actions/interactions
   - `ActionTypes` - Action type definitions

2. **Google Gemini API Key** (free tier)
   - Get one at: https://aistudio.google.com/app/apikey

3. **.NET 8.0 SDK** or later
   - Download from: https://dotnet.microsoft.com/download

## Database Schema

### Expected Table Structures

```sql
-- Clients Table
CREATE TABLE Clients (
    ClientId INT PRIMARY KEY IDENTITY(1,1),
    ClientName NVARCHAR(255) NOT NULL,
    Email NVARCHAR(255),
    Phone NVARCHAR(20),
    Company NVARCHAR(255),
    CurrentStatus NVARCHAR(50),
    CreatedDate DATETIME,
    LastUpdated DATETIME,
    EstimatedValue INT,
    Industry NVARCHAR(100)
);

-- ActionTypes Table
CREATE TABLE ActionTypes (
    ActionTypeId INT PRIMARY KEY IDENTITY(1,1),
    ActionName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    Category INT
);

-- ClientActions Table
CREATE TABLE ClientActions (
    ActionId INT PRIMARY KEY IDENTITY(1,1),
    ClientId INT NOT NULL,
    ActionTypeId INT NOT NULL,
    ActionDate DATETIME NOT NULL,
    Notes NVARCHAR(MAX),
    Status NVARCHAR(100),
    Value DECIMAL(10,2),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (ActionTypeId) REFERENCES ActionTypes(ActionTypeId)
);
```

## Setup Instructions

### Step 1: Clone/Download Project
```bash
# Navigate to the project directory
cd LeadSummarizerService
```

### Step 2: Configure Database Connection

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=YOUR_DATABASE_NAME;Trusted_Connection=True;Encrypt=false;"
  },
  "GeminiApi": {
    "ApiKey": "YOUR_GEMINI_API_KEY_HERE",
    "Endpoint": "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent",
    "TimeoutSeconds": 30
  },
  "SummarizationSettings": {
    "LookbackMonths": 6,
    "MaxTokensInPrompt": 2000,
    "TemperatureForAI": 0.7
  }
}
```

**Configuration Options:**

| Setting | Description | Example |
|---------|-------------|---------|
| `DefaultConnection` | SQL Server connection string | See table above |
| `GeminiApi:ApiKey` | Your Gemini API key | abc123xyz... |
| `GeminiApi:Endpoint` | Gemini API endpoint URL | https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent |
| `GeminiApi:TimeoutSeconds` | API request timeout | 30 |
| `LookbackMonths` | How far back to analyze actions | 6 |

### Step 3: Get Gemini API Key

1. Visit: https://aistudio.google.com/app/apikey
2. Click "Create API Key" 
3. Copy the generated key
4. Paste into `appsettings.json` under `GeminiApi:ApiKey`

### Step 4: Restore NuGet Packages

```bash
dotnet restore
```

### Step 5: Build Project

```bash
dotnet build
```

## Running the Application

### Interactive Mode (Console)

```bash
dotnet run
```

Then select from the menu:
- Option 1: Summarize a specific lead (enter Client ID)
- Option 2: Summarize all leads
- Option 3: Exit

### Example Output

```
=== Lead Management Summarization Service ===

Lead Summary - John Smith (ID: 1)
================================================================================
Generated: 2025-12-23 14:30:45

CURRENT STATUS ANALYSIS:
John Smith's lead is currently in the "Active" stage with recent engagement 
indicating strong interest. The company size and industry suggest high potential value.

BEHAVIOR ANALYSIS:
The client shows consistent engagement patterns over the past 6 months with 4 
interactions. Recent activities suggest they are moving towards decision phase.

RISK LEVEL: Low
ESTIMATED CLOSE DATE: 21 days

RECOMMENDED NEXT STEPS:
1. Schedule product demo for next week
2. Provide ROI analysis specific to their company
3. Prepare contract documentation
4. Address any outstanding questions via email
```

## Data Models

### ClientProfile
Represents a complete snapshot of a lead with their action history.

```csharp
public class ClientProfile
{
    public ClientData Client { get; set; }           // Current lead data
    public List<ClientAction> Actions { get; set; }  // Historical actions
    public DateTime AnalysisDate { get; set; }       // When analyzed
}
```

### LeadSummary
The output of the AI analysis - actionable insights.

```csharp
public class LeadSummary
{
    public int ClientId { get; set; }
    public string ClientName { get; set; }
    public string CurrentStatusAnalysis { get; set; }     // AI analysis of current state
    public string BehaviorAnalysis { get; set; }          // Pattern analysis
    public string RecommendedNextSteps { get; set; }      // Action items
    public string RiskLevel { get; set; }                 // High/Medium/Low
    public DateTime GeneratedAt { get; set; }
    public int? EstimatedCloseDate { get; set; }          // Days to close
}
```

## AI Summarization Logic

The service builds a detailed prompt containing:
1. **Lead Information**: Name, company, industry, estimated value, status
2. **Action History**: Chronological list of all interactions (last 6 months)
3. **Context**: Specific instructions for analysis

The Gemini AI model returns structured analysis covering:
- Current Status Analysis
- Behavior Patterns
- Risk Assessment
- Recommended Next Steps
- Estimated Close Timeline

The response is parsed to extract these sections and structured into `LeadSummary`.

## Integration with Your Main Application

### Method 1: Direct Service Usage

```csharp
// In your existing application
var summarizationService = serviceProvider.GetRequiredService<ILeadSummarizationService>();
var summary = await summarizationService.SummarizeLeadAsync(clientId);
```

### Method 2: As a Scheduled Job

```csharp
// Using a background service or scheduled task
var summaries = await summarizationService.SummarizeAllLeadsAsync();
// Save to database or send notifications
```

### Method 3: API Endpoint

Create an ASP.NET Core controller:

```csharp
[ApiController]
[Route("api/[controller]")]
public class SummaryController : ControllerBase
{
    private readonly ILeadSummarizationService _service;

    public SummaryController(ILeadSummarizationService service)
    {
        _service = service;
    }

    [HttpGet("{clientId}")]
    public async Task<IActionResult> GetSummary(int clientId)
    {
        var summary = await _service.SummarizeLeadAsync(clientId);
        return Ok(summary);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllSummaries()
    {
        var summaries = await _service.SummarizeAllLeadsAsync();
        return Ok(summaries);
    }
}
```

## Key Features

✅ **Multi-Table Analysis** - Combines client data with action history for holistic view
✅ **AI-Powered Insights** - Uses Gemini 2.5 Flash for intelligent analysis
✅ **Free Tier Compatible** - Works with Google Gemini's free API tier
✅ **Efficient Data Retrieval** - Uses Dapper for fast SQL Server queries
✅ **Structured Output** - Parses AI response into actionable data
✅ **Error Handling** - Robust error handling with retry logic
✅ **Dependency Injection** - Clean, testable architecture
✅ **Configurable** - Easy customization via appsettings.json

## Testing

### Quick Test without Database

Modify `Program.cs` to test with mock data:

```csharp
// Create mock profile
var mockProfile = new ClientProfile
{
    Client = new ClientData 
    { 
        ClientId = 1, 
        ClientName = "Test Client",
        Company = "Test Corp",
        CurrentStatus = "Active",
        EstimatedValue = 50000
    },
    Actions = new List<ClientAction>
    {
        new ClientAction 
        { 
            ActionDate = DateTime.Now.AddMonths(-1), 
            ActionName = "Email Sent",
            Notes = "Sent product overview"
        }
    }
};

var prompt = BuildPrompt(mockProfile);  // Build and test prompt
```

## Troubleshooting

### Issue: "DefaultConnection string is missing"
**Solution**: Verify `appsettings.json` has correct connection string

### Issue: "Gemini API Key is missing"
**Solution**: 
1. Get API key from https://aistudio.google.com/app/apikey
2. Update `appsettings.json`
3. Restart application

### Issue: "Client with ID X not found"
**Solution**: Verify the Client ID exists in your database

### Issue: API timeout errors
**Solution**: Increase `TimeoutSeconds` in `appsettings.json` (default: 30s)

### Issue: "Unexpected response format from Gemini API"
**Solution**: Check that API key is valid and has API access enabled

## Performance Considerations

- **Single Lead**: ~2-5 seconds (1 SQL query + 1 API call)
- **All Leads**: Linear scaling based on number of clients
- **Data**: Optimized for 100+ clients with 6-month lookback
- **API Rate Limits**: Free tier is generous but implement queuing for 1000+ leads

## Security Considerations

⚠️ **Never hardcode API keys** - Use environment variables or Azure Key Vault
⚠️ **Sanitize logs** - Don't log client PII
⚠️ **Validate input** - Always validate Client IDs
⚠️ **Connection strings** - Use least-privilege SQL Server user

## Next Steps

1. ✅ Configure `appsettings.json` with your database and API key
2. ✅ Verify SQL Server tables match expected schema
3. ✅ Test with single lead: `dotnet run` → Option 1
4. ✅ Test with all leads: `dotnet run` → Option 2
5. ✅ Integrate into your main application
6. ✅ Deploy to production environment

## Support

For issues with:
- **Gemini API**: https://ai.google.dev/
- **.NET/C#**: https://docs.microsoft.com/
- **SQL Server**: https://docs.microsoft.com/sql/
- **Dapper**: https://github.com/DapperLib/Dapper

## License

This project is part of VoiceRoomAI's internal tools.
