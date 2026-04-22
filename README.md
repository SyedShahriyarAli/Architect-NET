# Architect.NET

> **Learn software architecture by refactoring real C# code — scored by Roslyn AST analysis.**

Architect.NET is a browser-based gamified learning platform for C# developers. Players receive poorly written codebases and must refactor them using SOLID principles and GoF design patterns. Scoring is based on **code structure**, not test output — powered by the Roslyn compiler API.

---

## The Problem It Solves

LeetCode teaches algorithms. Pluralsight teaches theory. Neither teaches you *why* `new ConcreteClass()` inside a business class is a problem — or *feels* the consequence when requirements change.

Architect.NET makes that consequence real through the **Curveball Mechanic**: after you refactor a codebase, a new requirement is injected (e.g. "Add Apple Pay support"). If you applied Open/Closed Principle correctly, the change is a single new file. If you didn't, you're rewriting large chunks — and you understand OCP in a way no article could teach.

---

## Features

| Feature | Status |
|---|---|
| 3 fully scored challenges (Payment Processor, Order System, Notification Factory) | ✅ |
| Roslyn AST scoring engine — structural analysis, no test execution | ✅ |
| Monaco Editor (VS Code engine) in the browser | ✅ |
| The Curveball — Phase 2 requirement reveal after submit | ✅ |
| Score breakdown — per-rule pass/fail with point values | ✅ |
| User accounts — register, login, cookie auth | ✅ |
| Submission persistence — best score per challenge tracked | ✅ |
| Per-challenge Leaderboard | ✅ |
| Global Leaderboard index | ✅ |
| Profile page — submission history + progress bars | ✅ |
| Skill tree — Creational/Structural/Behavioral unlock after SOLID completion | ✅ |
| Auto database migration on startup | ✅ |
| Dynamic challenge discovery — add a file, it appears automatically | ✅ |

---

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | Blazor Server (.NET 8) |
| Code Editor | Monaco Editor via BlazorMonaco |
| Code Analysis | Roslyn — `Microsoft.CodeAnalysis.CSharp 4.9.2` |
| Backend | ASP.NET Core 8 Minimal APIs + Razor Components |
| Database | SQL Server + Entity Framework Core 8 |
| Auth | ASP.NET Core Cookie Authentication + BCrypt.Net |
| Testing | xUnit — 34 Roslyn analyzer unit tests |

---

## Project Structure

```
Architect.NET/
├── src/
│   ├── ArchitectNET.Analyzer/       # Roslyn scoring engine + challenge definitions
│   │   ├── Analyzers/
│   │   │   ├── ChallengeScorer.cs   # Invokes rule.Evaluator(syntaxRoot) per rule
│   │   │   └── RuleChecks.cs        # Reusable Roslyn check helpers
│   │   ├── Challenges/
│   │   │   ├── ChallengeRegistry.cs # Auto-discovers challenges via reflection
│   │   │   ├── Challenge01_PaymentProcessor.cs
│   │   │   ├── Challenge02_OrderSystem.cs
│   │   │   └── Challenge03_NotificationFactory.cs
│   │   └── Models/
│   │       ├── Challenge.cs         # Challenge + AnalyzerRule (with Evaluator delegate)
│   │       └── ScoreReport.cs
│   │
│   ├── ArchitectNET.Data/           # EF Core — entities, repositories, migrations
│   │   ├── ArchitectDbContext.cs
│   │   ├── Entities/
│   │   └── Repositories/
│   │
│   └── ArchitectNET.Web/            # Blazor Server app
│       ├── Components/
│       │   ├── Pages/
│       │   │   ├── Home.razor           # Challenge grid + skill tree lock
│       │   │   ├── ChallengePage.razor  # 3-panel layout: briefing | editor | score
│       │   │   ├── Leaderboard.razor    # Per-challenge leaderboard
│       │   │   ├── LeaderboardIndex.razor  # Global leaderboard
│       │   │   ├── Profile.razor        # User submission history
│       │   │   ├── Login.razor
│       │   │   └── Register.razor
│       │   └── Shared/
│       │       ├── ScoreBreakdown.razor
│       │       └── CurveballReveal.razor
│       ├── Services/
│       │   ├── ChallengeService.cs  # Delegates to ChallengeRegistry + ChallengeScorer
│       │   └── AuthService.cs
│       └── Endpoints/
│           └── AccountEndpoints.cs  # Minimal API: register / login / logout
│
└── tests/
    └── ArchitectNET.Analyzer.Tests/ # 34 xUnit tests for Roslyn scoring rules
```

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (local instance, or update the connection string for any provider)

### 1. Clone & restore

```bash
git clone https://github.com/SyedShahriyarAli/architect-net.git
cd architect-net
dotnet restore
```

### 2. Configure the connection string

Edit `src/ArchitectNET.Web/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Server=<YOUR_SERVER_NAME>;Database=ArchitectNET;User ID=<YOUR_USER_ID>;Password=<YOUR_PASSWORD>;TrustServerCertificate=True;"
  }
}
```

### 3. Run

```bash
dotnet run --project src/ArchitectNET.Web
```

The database is created and migrations are applied automatically on first run. No `dotnet ef database update` needed.

### 4. Run tests

```bash
dotnet test tests/ArchitectNET.Analyzer.Tests
```

---

## How the Scoring Engine Works

All scoring happens through the **Roslyn Syntax API** — no code is compiled or executed.

```
Player submits C# code
        ↓
CSharpSyntaxTree.ParseText(submittedCode)
        ↓
For each AnalyzerRule → rule.Evaluator(syntaxRoot)
        ↓
Aggregate: rewards earned - penalties incurred
        ↓
TotalScore / MaxScore → unlock Curveball if ≥ 60%
```

Each challenge defines its own evaluation logic as `Func<SyntaxNode, bool>` delegates on each `AnalyzerRule`, using the reusable helpers in `RuleChecks`. `ChallengeScorer` has no knowledge of individual challenges — it just calls the delegate.

### Example rule (from Challenge 01)

```csharp
new AnalyzerRule
{
    RuleId    = "OCP-001",
    Description = "No if/else or switch branching on payment type inside PaymentProcessor",
    PointValue = 20,
    Severity  = AnalyzerSeverity.Error,
    Evaluator = root => !RuleChecks.HasBranchingOnKeyword("PaymentProcessor", root, "type")
}
```

---

## Adding a New Challenge

1. Create `src/ArchitectNET.Analyzer/Challenges/Challenge04_YourName.cs`
2. Implement `public static class Challenge04_YourName` with a `public static Challenge Create()` method
3. Set `Evaluator` on each `AnalyzerRule` using helpers from `RuleChecks`
4. That's it — `ChallengeRegistry` discovers it via reflection; no registration needed anywhere else

---

## The Curveball Mechanic

After Phase 1 scoring, if the player scored ≥ 60%, the Phase 2 requirement is revealed. This is the second requirement that was always coming — the one that exposes whether the architecture is genuinely open for extension.

**Challenge 01 example:**
- Phase 1: Refactor `PaymentProcessor` to use `IPaymentGateway` (DIP + OCP)
- Curveball: "Add Apple Pay" — if OCP was applied, this is one new class, zero existing changes
