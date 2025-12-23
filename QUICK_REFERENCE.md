# Lead Summarization Service - Quick Reference

## 🚀 Getting Started (5 Minutes)

### 1. Configure
Edit `LeadSummarizerService/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DB;Trusted_Connection=True;Encrypt=false;"
  },
  "GeminiApi": {
    "ApiKey": "YOUR_GEMINI_API_KEY"
  }
}
```

### 2. Get API Key
Visit: https://aistudio.google.com/app/apikey → Create API Key → Copy → Paste in appsettings.json

### 3. Create Database
Run in SQL Server Management Studio:
```sql
-- 1. DatabaseSchema.sql (creates tables)
-- 2. SampleData.sql (inserts test data - optional)
```

### 4. Run
```bash
cd LeadSummarizerService
dotnet restore
dotnet build
dotnet run
```

---

## 📁 Project Structure

```
LeadSummarizerService/
├── Models/          → Data classes (Client, Action, Summary)
├── Data/            → Database queries (Dapper + SQL Server)
├── Services/        → Business logic (Gemini AI, Summarization)
├── Program.cs       → Interactive CLI
├── appsettings.json → Configuration
└── Documentation/   → README, QUICK_START, INTEGRATION_GUIDE
```

---

## 💡 How It Works

```
1. Query SQL Server
   ↓ ClientRepository
   ↓ Get: Clients + Actions (last 6 months)
   ↓
2. Build AI Prompt
   ↓ LeadSummarizationService
   ↓ Combine: Client info + Action history
   ↓
3. Call Gemini API
   ↓ GeminiClient
   ↓ Send: Formatted prompt
   ↓
4. Parse Response
   ↓ Extract: Status, Behavior, Risk, Actions, Timeline
   ↓
5. Return LeadSummary
   ↓ ClientName, Analysis, Recommendations, RiskLevel
```

---

## 🔧 Configuration

| Setting | Location | Example |
|---------|----------|---------|
| **SQL Server Connection** | `appsettings.json` → `ConnectionStrings:DefaultConnection` | `Server=localhost;Database=MyDB;Trusted_Connection=True;` |
| **Gemini API Key** | `appsettings.json` → `GeminiApi:ApiKey` | `abc123xyz...` |
| **Gemini Endpoint** | `appsettings.json` → `GeminiApi:Endpoint` | `https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent` |
| **Lookback Period** | `appsettings.json` → `SummarizationSettings:LookbackMonths` | `6` (default) |
| **API Timeout** | `appsettings.json` → `GeminiApi:TimeoutSeconds` | `30` (seconds) |

---

## 📊 Database Tables

### Clients
```sql
ClientId (PK), ClientName, Email, Phone, Company, 
CurrentStatus, CreatedDate, LastUpdated, EstimatedValue, Industry
```

### ClientActions
```sql
ActionId (PK), ClientId (FK), ActionTypeId (FK), 
ActionDate, Notes, Status, Value
```

### ActionTypes
```sql
ActionTypeId (PK), ActionName, Description, Category
```

---

## 🎯 Usage

### Run Interactive CLI
```bash
dotnet run
```

**Menu Options:**
- Option 1: Summarize one lead (enter Client ID)
- Option 2: Summarize all leads
- Option 3: Exit

### Example Output
```
Lead Summary - John Smith (ID: 1)
================================================================================
CURRENT STATUS ANALYSIS:
John Smith is an active prospect with strong engagement...

BEHAVIOR ANALYSIS:
Shows consistent interaction patterns over 6 months...

RISK LEVEL: Low
ESTIMATED CLOSE DATE: 21 days

RECOMMENDED NEXT STEPS:
1. Schedule product demo
2. Provide ROI analysis
3. Prepare contract
```

---

## 🔌 Integration Options

### Option 1: Direct Service (Fastest)
```csharp
services.AddLeadSummarizerServices(configuration);

var summary = await summarizationService.SummarizeLeadAsync(clientId);
```

### Option 2: REST API
```csharp
[HttpGet("api/summary/{clientId}")]
public async Task<IActionResult> GetSummary(int clientId)
    => Ok(await _service.SummarizeLeadAsync(clientId));
```

### Option 3: Background Job
```csharp
RecurringJob.AddOrUpdate<ILeadSummarizationService>(
    "daily-summaries",
    service => service.SummarizeAllLeadsAsync(),
    Cron.Daily(9, 0)
);
```

### Option 4: Event Handler
```csharp
public async Task OnLeadUpdated(int clientId)
    => await _summaryHandler.OnLeadUpdated(clientId);
```

### Option 5: Save to Database
```csharp
var summary = await _service.SummarizeLeadAsync(clientId);
await _summaryRepository.SaveAsync(summary);
```

---

## 🛠️ Troubleshooting

| Error | Solution |
|-------|----------|
| "DefaultConnection string is missing" | Add connection string to `appsettings.json` |
| "Gemini API Key is missing" | Get API key from https://aistudio.google.com/app/apikey |
| "Client with ID X not found" | Verify Client ID exists in database (run SampleData.sql) |
| "Cannot connect to SQL Server" | Check server name, database, and SQL Server is running |
| "API timeout error" | Increase `TimeoutSeconds` in `appsettings.json` |
| "Unexpected response from Gemini" | Verify API key is valid and has API access enabled |

---

## 📚 Documentation Files

| File | Purpose |
|------|---------|
| **README.md** | Comprehensive guide with examples |
| **QUICK_START.md** | 5-minute setup instructions |
| **INTEGRATION_GUIDE.md** | 5 ways to integrate into your app |
| **DatabaseSchema.sql** | Create database tables |
| **SampleData.sql** | Insert test data |
| **IMPLEMENTATION_SUMMARY.md** | Complete project overview |

---

## 🔐 Security Checklist

✅ Store API key in `appsettings.json` (not in code)
✅ Never commit `appsettings.json` with real secrets
✅ Use environment variables for production
✅ Add authentication to API endpoints
✅ Validate all input (Client IDs, etc.)
✅ Don't log PII (personally identifiable information)
✅ Use HTTPS for API endpoints

---

## 📈 Performance Tips

- **Single Lead**: ~2-5 seconds
- **5 Leads**: ~10-25 seconds
- **100 Leads**: ~5-10 minutes
- **Caching**: Cache recent summaries (don't change frequently)
- **Batch Processing**: Process multiple leads in parallel (watch rate limits)

---

## 🎯 Key Features

✅ Analyzes 2+ SQL Server tables
✅ Combines client data + action history
✅ AI-powered summaries using Google Gemini (free)
✅ Structured output (status, behavior, risk, actions)
✅ Error handling & retry logic
✅ Production-ready code
✅ Multiple integration options
✅ Comprehensive documentation

---

## 🚢 Next Steps

### Today
1. Update `appsettings.json`
2. Run `DatabaseSchema.sql`
3. Run `SampleData.sql`
4. Run `dotnet run` and test

### This Week
1. Verify AI quality on your real leads
2. Adjust prompts if needed
3. Test error scenarios
4. Choose integration approach

### Next Week
1. Integrate into main application
2. Set up API endpoints or scheduled jobs
3. Add logging/monitoring
4. Deploy to staging

### Production
1. Move API key to Azure Key Vault
2. Add authentication
3. Set up rate limiting
4. Monitor usage
5. Deploy to production

---

## 📞 Support

- **Gemini API**: https://ai.google.dev/
- **.NET Documentation**: https://docs.microsoft.com/dotnet/
- **SQL Server**: https://docs.microsoft.com/sql/
- **Dapper**: https://github.com/DapperLib/Dapper

---

## 🎓 Learning Resources

This project demonstrates:
- **Clean Architecture** - Separation of concerns
- **Dependency Injection** - IoC container usage
- **Async/Await** - Async programming patterns
- **API Integration** - REST API client implementation
- **Error Handling** - Graceful error management
- **Configuration** - appsettings.json usage
- **Database Access** - Dapper ORM usage
- **AI Integration** - LLM API integration

---

**You're ready! Configure, build, and run.** 🚀

```bash
cd LeadSummarizerService
dotnet run
```

Questions? Check the documentation files in the project directory.
