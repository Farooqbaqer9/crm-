# Lead Summarization Service - Quick Start Guide

## 5-Minute Setup

### 1. Get Your Gemini API Key (2 minutes)
1. Go to https://aistudio.google.com/app/apikey
2. Click "Create API Key"
3. Copy the key (keep it safe!)

### 2. Configure the Application (1 minute)

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DB;Trusted_Connection=True;Encrypt=false;"
  },
  "GeminiApi": {
    "ApiKey": "YOUR_GEMINI_API_KEY_HERE",
    "Endpoint": "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent",
    "TimeoutSeconds": 30
  },
  "SummarizationSettings": {
    "LookbackMonths": 6
  }
}
```

**Replace:**
- `YOUR_SERVER` - Your SQL Server name (e.g., `localhost` or `DESKTOP-ABC123`)
- `YOUR_DB` - Your database name
- `YOUR_GEMINI_API_KEY_HERE` - Your Gemini API key from step 1

### 3. Setup Database (1 minute)

Run in SQL Server Management Studio:

```sql
-- 1. Create schema and tables
-- Open: DatabaseSchema.sql
-- Run it in your database

-- 2. (Optional) Add sample data
-- Open: SampleData.sql
-- Run it to add test data
```

### 4. Build & Run (1 minute)

```bash
# In the project directory
dotnet restore
dotnet build
dotnet run
```

## What Happens Next

When you run the app:

```
=== Lead Management Summarization Service ===

Options:
1. Summarize a specific lead (by ID)
2. Summarize all leads
3. Exit

Enter your choice (1-3): 
```

### Option 1: Summarize One Lead
```
Enter your choice (1-3): 1
Enter Client ID: 1
```
Returns AI summary for that client.

### Option 2: Summarize All Leads
```
Enter your choice (1-3): 2
```
Generates summaries for all clients in database.

## Expected AI Output

The AI will analyze and provide:

```
CURRENT STATUS ANALYSIS:
[AI assessment of current lead stage and situation]

BEHAVIOR ANALYSIS:
[Pattern analysis from action history]

RISK LEVEL: Low/Medium/High

ESTIMATED CLOSE DATE: X days

RECOMMENDED NEXT STEPS:
1. [Action 1]
2. [Action 2]
...
```

## Troubleshooting

| Problem | Solution |
|---------|----------|
| "DefaultConnection string is missing" | Add connection string to `appsettings.json` |
| "Gemini API Key is missing" | Add valid API key to `appsettings.json` |
| "Client with ID X not found" | Verify Client ID exists in database (check sample data was inserted) |
| "Connection timeout" | Check SQL Server is running and accessible |
| Cannot connect to SQL Server | Verify server name and database exist |

## Next Steps

1. ✅ **Test with mock data** - Insert `SampleData.sql` and run option 2
2. ✅ **Test with real data** - Connect to your actual database and summarize leads
3. ✅ **Integrate into your app** - Reference the service in your main application
4. ✅ **Deploy** - Set environment variables for production

## File Reference

| File | Purpose |
|------|---------|
| `appsettings.json` | Configuration (connection string, API key) |
| `DatabaseSchema.sql` | Create database tables |
| `SampleData.sql` | Insert test data for demos |
| `Program.cs` | Interactive CLI entry point |
| `LeadSummarizerService.csproj` | Project file with dependencies |
| `README.md` | Full documentation |

## Common SQL Server Connection Strings

```
# Local (Windows Auth)
Server=(localdb)\mssqllocaldb;Database=MyDB;Trusted_Connection=True;Encrypt=false;

# Local Named Instance
Server=COMPUTERNAME\SQLEXPRESS;Database=MyDB;Trusted_Connection=True;Encrypt=false;

# Remote with SQL Auth
Server=myserver.database.windows.net;Database=MyDB;User Id=sa;Password=MyPassword;

# Azure SQL Database
Server=myserver.database.windows.net;Database=MyDB;User Id=myuser@myserver;Password=MyPassword;Encrypt=True;
```

## Gemini API Limits (Free Tier)

- **Rate**: Up to 60 requests per minute
- **Tokens**: Generous free quota
- **Cost**: $0
- **Models**: Gemini 2.5 Flash

Perfect for lead management use cases!

## Need Help?

1. Check `README.md` for detailed documentation
2. Review `Program.cs` to understand the flow
3. Check Gemini API docs: https://ai.google.dev/
4. SQL Server help: https://docs.microsoft.com/sql/

---

**You're all set! Run `dotnet run` and start summarizing leads with AI.**
