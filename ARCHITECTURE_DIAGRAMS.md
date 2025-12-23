# System Architecture Diagram

## Overall Data Flow

```
┌─────────────────────────────────────────────────────────────────────────┐
│                    USER INTERACTION LAYER                               │
│                                                                          │
│   ┌──────────────────────────────────────────────────────────────────┐  │
│   │                  Program.cs (Interactive CLI)                    │  │
│   │  ┌─────────────────────────────────────────────────────────┐   │  │
│   │  │  Menu:                                                  │   │  │
│   │  │  1. Summarize specific lead (enter Client ID)           │   │  │
│   │  │  2. Summarize all leads                                 │   │  │
│   │  │  3. Exit                                                │   │  │
│   │  └─────────────────────────────────────────────────────────┘   │  │
│   └──────────────────────────────────────────────────────────────────┘  │
│                                      │                                    │
└──────────────────────────────────────┼────────────────────────────────────┘
                                       │
                                       ▼
┌─────────────────────────────────────────────────────────────────────────┐
│              SERVICE ORCHESTRATION LAYER                                 │
│                                                                          │
│   ┌──────────────────────────────────────────────────────────────────┐  │
│   │    LeadSummarizationService.cs                                   │  │
│   │                                                                  │  │
│   │   ┌──────────────────┐         ┌──────────────────┐            │  │
│   │   │ SummarizeLead    │         │  BuildPrompt()   │            │  │
│   │   │ Async()          │         │  - Format client │            │  │
│   │   └────────┬─────────┘         │  - List actions  │            │  │
│   │            │                   │  - Add context   │            │  │
│   │            │                   └────────┬─────────┘            │  │
│   │            │                            │                      │  │
│   │            │     ┌──────────────────────┴────────────────┐     │  │
│   │            │     ▼                                       ▼     │  │
│   │   ┌────────────────────┐                   ┌──────────────────┐ │  │
│   │   │ ParseAIResponse()  │                   │ ExtractSections()│ │  │
│   │   │ - Parse response   │                   │ - Extract status │ │  │
│   │   │ - Extract sections │                   │ - Extract risk   │ │  │
│   │   │ - Create LeadSummary                   │ - Extract actions│ │  │
│   │   └────────┬───────────┘                   └──────────────────┘ │  │
│   │            │                                                     │  │
│   │            └──────────────────┬──────────────────────────────────┘  │
│   └───────────────────────────────┼──────────────────────────────────┘  │
│                                   │                                      │
└───────────────────────────────────┼──────────────────────────────────────┘
                                    │
                  ┌─────────────────┴─────────────────┐
                  │                                   │
                  ▼                                   ▼
┌──────────────────────────────────┐  ┌──────────────────────────────────┐
│     DATA ACCESS LAYER             │  │   AI SERVICE LAYER              │
│                                  │  │                                  │
│  ClientRepository.cs             │  │  GeminiClient.cs                │
│                                  │  │                                  │
│  ┌────────────────────────────┐  │  │  ┌──────────────────────────┐  │
│  │ GetClientProfileAsync()    │  │  │  │ GenerateTextAsync()      │  │
│  │ - Get client by ID         │  │  │  │ - Build request JSON     │  │
│  │ - Get client actions       │  │  │  │ - Call Gemini API        │  │
│  │ - Combine into profile     │  │  │  │ - Parse JSON response    │  │
│  └────────────────────────────┘  │  │  │ - Handle errors/retries  │  │
│                                  │  │  └──────────────────────────┘  │
│  ┌────────────────────────────┐  │  │                                  │
│  │ GetClientActionsAsync()    │  │  │  ┌──────────────────────────┐  │
│  │ - Query by ClientId        │  │  │  │ Model Objects:           │  │
│  │ - Filter by date range     │  │  │  │ - GeminiRequest          │  │
│  │ - JOIN with ActionTypes    │  │  │  │ - GeminiResponse         │  │
│  │ - Map to ClientAction      │  │  │  │ - GeminiCandidate        │  │
│  └────────────────────────────┘  │  │  └──────────────────────────┘  │
│                                  │  │                                  │
└──────────────────┬───────────────┘  └──────────────────┬───────────────┘
                   │                                      │
                   ▼                                      ▼
        ┌──────────────────────┐          ┌──────────────────────────────┐
        │   SQL SERVER DB      │          │   GOOGLE GEMINI API          │
        │                      │          │                              │
        │ Tables:              │          │ Endpoint:                    │
        │ - Clients            │          │ generativelanguage.          │
        │ - ClientActions      │          │ googleapis.com/v1beta/       │
        │ - ActionTypes        │          │ models/gemini-2.5-flash:     │
        │                      │          │ generateContent              │
        │ Indexes:             │          │                              │
        │ - ClientId           │          │ Free Tier:                   │
        │ - ActionDate         │          │ - 60 req/min                 │
        │                      │          │ - 1M token context           │
        └──────────────────────┘          │ - No cost                    │
                                          └──────────────────────────────┘
```

---

## Dependency Injection Container

```
┌─────────────────────────────────────────────────────────────────┐
│         ServiceConfiguration.cs (DI Setup)                       │
│                                                                  │
│  ┌────────────────────────────────────────────────────────────┐│
│  │ services.AddLeadSummarizerServices()                       ││
│  │                                                             ││
│  │ Register:                                                   ││
│  │                                                             ││
│  │ ┌─────────────────────────────────────────────────────┐   ││
│  │ │ IHttpClientFactory → HttpClient (Singleton)        │   ││
│  │ │   ↓ Used by:                                        │   ││
│  │ │   └→ IGeminiClient → GeminiClient                  │   ││
│  │ └─────────────────────────────────────────────────────┘   ││
│  │                                                             ││
│  │ ┌─────────────────────────────────────────────────────┐   ││
│  │ │ IClientRepository → ClientRepository (Scoped)      │   ││
│  │ │   ↓ Depends on:                                     │   ││
│  │ │   └→ ConnectionString from IConfiguration          │   ││
│  │ └─────────────────────────────────────────────────────┘   ││
│  │                                                             ││
│  │ ┌─────────────────────────────────────────────────────┐   ││
│  │ │ ILeadSummarizationService →                         │   ││
│  │ │ LeadSummarizationService (Scoped)                   │   ││
│  │ │   ↓ Depends on:                                     │   ││
│  │ │   ├→ IClientRepository                             │   ││
│  │ │   ├→ IGeminiClient                                 │   ││
│  │ │   └→ lookbackMonths (config value)                │   ││
│  │ └─────────────────────────────────────────────────────┘   ││
│  │                                                             ││
│  │ Validate Configuration:                                    ││
│  │ ✓ Connection string not empty                             ││
│  │ ✓ API key not empty                                       ││
│  │ ✓ API key not placeholder                                ││
│  │                                                             ││
│  └────────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                    Program.cs gets services
                    from DI container
```

---

## Data Model Relationships

```
┌─────────────────────────────────────────────────────────────┐
│                    CLIENT PROFILE                            │
│  (Combines client data with their action history)           │
│                                                              │
│  ┌──────────────────┐          ┌──────────────────────────┐ │
│  │  ClientData      │          │  List<ClientAction>      │ │
│  │  ────────────    │          │  ─────────────────       │ │
│  │  ClientId ●      │          │  ActionId       (1)      │ │
│  │  ClientName      │  1  ──── ────  ClientId ─────► ●    │ │
│  │  Email           │               ActionDate       │     │ │
│  │  Company         │               ActionName       │     │ │
│  │  CurrentStatus   │               Notes            │     │ │
│  │  EstimatedValue  │               Status           │     │ │
│  │  Industry        │               Value            │     │ │
│  │                  │          │  ActionId       (2)      │ │
│  └──────────────────┘          │  ClientId ─────► ●      │ │
│         ▲                       │  ActionDate               │ │
│         │                       │  ...                      │ │
│         │                       │                          │ │
│         │                       │  ActionId       (N)      │ │
│         │                       │  ClientId ─────► ●      │ │
│         │                       │  ...                      │ │
│         │                       └──────────────────────────┘ │
│  AnalysisDate                                               │
│                                                              │
│  One ClientProfile = One Client + Their Action History      │
└─────────────────────────────────────────────────────────────┘
                              │
                              │ Processed by AI
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                  LEAD SUMMARY (AI Output)                    │
│  (AI-generated insights and recommendations)                │
│                                                              │
│  ClientId                        (Reference to source)      │
│  ClientName                      (For display)              │
│  CurrentStatusAnalysis  ◄──┐     (AI analysis)             │
│  BehaviorAnalysis       ◄──┤     (Pattern detection)       │
│  RiskLevel (High/Med/Lo)◄──┼─────  (AI assessment)         │
│  RecommendedNextSteps   ◄──┤     (Action items)            │
│  EstimatedCloseDate     ◄──┘     (Timeline forecast)       │
│  GeneratedAt                     (Timestamp)                │
└─────────────────────────────────────────────────────────────┘
```

---

## Request-Response Flow

```
USER INPUT
   │
   ├─ Option 1: ClientId (single lead)
   │
   └─ Option 2: (all leads - batch)
           │
           ▼
    ┌──────────────────────────────┐
    │ LeadSummarizationService     │
    │ .SummarizeLeadAsync(id)      │
    │ .SummarizeAllLeadsAsync()    │
    └──────────────┬───────────────┘
                   │
                   ▼
         ┌────────────────────────┐
         │ ClientRepository       │
         │ .GetClientProfileAsync │
         └────────────┬───────────┘
                      │
              ┌───────┴────────┐
              ▼                ▼
         ┌──────────┐   ┌─────────────────────┐
         │ Clients  │   │ ClientActions       │
         │ Table    │   │ + ActionTypes JOIN  │
         │ SQL Qry  │   │ Date Filtered       │
         └──────────┘   └─────────────────────┘
              │                    │
              └────────┬───────────┘
                       ▼
            ClientProfile Object
           (client + action history)
                       │
                       ▼
       ┌──────────────────────────────────┐
       │ LeadSummarizationService         │
       │ .BuildPrompt(clientProfile)      │
       │                                  │
       │ Output:                          │
       │ "Lead: John Smith                │
       │  Company: Tech Inc               │
       │  Status: Active                  │
       │  History:                        │
       │  [2024-11-01] Email sent...      │
       │  [2024-11-15] Demo scheduled...  │
       │  ...                             │
       │                                  │
       │  Analyze and provide:            │
       │  1. Status analysis              │
       │  2. Behavior patterns            │
       │  3. Risk level                   │
       │  4. Next steps                   │
       │  5. Close timeline"              │
       └──────────────┬───────────────────┘
                      │
                      ▼
         ┌────────────────────────────┐
         │ GeminiClient               │
         │ .GenerateTextAsync(prompt) │
         │                            │
         │ HTTP POST to:              │
         │ generativelanguage.googleapis
         │ .com/v1beta/models/gemini
         │ -2.5-flash:generateContent │
         │                            │
         │ + Headers:                 │
         │   Content-Type: app/json   │
         │   Auth: API Key            │
         └──────────────┬─────────────┘
                        │
                    30s timeout
                        │
                        ▼
          ┌─────────────────────────────┐
          │ Gemini API Response (JSON) │
          │                             │
          │ {                           │
          │   "candidates": [{          │
          │     "content": {            │
          │       "parts": [{           │
          │         "text":             │
          │         "Current Status...  │
          │         Behavior...         │
          │         Risk: Medium        │
          │         Next Steps...       │
          │         Close: 14 days"     │
          │       }]                    │
          │     }                       │
          │   }]                        │
          │ }                           │
          └──────────────┬──────────────┘
                         │
                         ▼
       ┌──────────────────────────────────┐
       │ LeadSummarizationService         │
       │ .ParseAIResponse(aiResponse)     │
       │                                  │
       │ Extract sections:                │
       │ - Current Status Analysis        │
       │ - Behavior Analysis              │
       │ - Risk Level                     │
       │ - Recommended Next Steps         │
       │ - Estimated Close Date           │
       └──────────────┬───────────────────┘
                      │
                      ▼
           LeadSummary Object
          (structured AI output)
                      │
                      ▼
          ┌─────────────────────────┐
          │ Program.cs              │
          │ DisplaySummary()        │
          │                         │
          │ Format and display:     │
          │ ================       │
          │ Lead: John Smith       │
          │ Risk: Medium           │
          │ Next Steps: ...        │
          │ Close: 14 days         │
          └─────────────────────────┘
                      │
                      ▼
                  USER SEES
               FORMATTED OUTPUT
```

---

## Configuration Hierarchy

```
┌────────────────────────────────────────────────┐
│          appsettings.json                      │
│  (Root configuration file - committed)         │
│                                                │
│  {                                             │
│    "ConnectionStrings": {                      │
│      "DefaultConnection": "Server=...;       │
│        Database=...;..."                      │
│    },                                         │
│    "GeminiApi": {                             │
│      "ApiKey": "YOUR_KEY_HERE",              │
│      "Endpoint": "https://...",              │
│      "TimeoutSeconds": 30                    │
│    },                                         │
│    "SummarizationSettings": {                │
│      "LookbackMonths": 6,                    │
│      "TemperatureForAI": 0.7                │
│    }                                         │
│  }                                            │
└────────┬───────────────────────────────────────┘
         │
    IConfiguration
    (Loaded by Program.cs)
         │
    ┌────┴────────────────────────────────────────┐
    │                                             │
    ▼                                             ▼
ServiceConfiguration.cs          Program.cs
(Reads values,                   (Uses IConfiguration
validates,                       for dependency
registers services)              injection)
    │                                             │
    ├─ ConnectionString                          └─ Creates services
    ├─ ApiKey                                     └─ Passes to services
    ├─ Endpoint
    ├─ TimeoutSeconds
    └─ LookbackMonths
```

---

## Error Handling Flow

```
User action (Run summarization)
         │
         ▼
Try {
    │
    ├─ QueryDatabase()
    │  │
    │  └─ Catch: SqlException
    │     └─ "Cannot connect to SQL Server"
    │        └─ Log error, rethrow
    │
    ├─ CallGeminiAPI()
    │  │
    │  ├─ Catch: HttpRequestException (429)
    │  │  └─ Wait 2s, retry
    │  │
    │  ├─ Catch: HttpRequestException (other)
    │  │  └─ "Failed to call Gemini API"
    │  │
    │  └─ Catch: TaskCanceledException
    │     └─ "API request timed out"
    │
    └─ ParseResponse()
       │
       └─ Catch: InvalidOperationException
          └─ "Unexpected response format"
}
Catch (Exception ex) {
    │
    ├─ Display user-friendly message
    ├─ Log full exception details
    │
    └─ Continue or rethrow based on severity
}
```

---

**This architecture ensures clean separation of concerns, testability, and maintainability.**
