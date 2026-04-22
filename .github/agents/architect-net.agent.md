---
name: architect-net
description: >
  Comprehensive planning, architecture, and development guidance skill for the Architect.NET
  gamified learning platform — a browser-based game that teaches .NET design patterns, SOLID
  principles, and software architecture through interactive refactoring challenges.

  Use this skill whenever the user mentions Architect.NET, asks about building challenges,
  scoring systems, Roslyn analyzers, Monaco editor integration, gamification mechanics,
  milestone planning, or any feature of the platform. Also trigger when the user asks
  how to structure a .NET challenge, how to detect code smells programmatically, how to
  evaluate C# architecture quality, or how to build a coding education platform in .NET.
  When in doubt, use this skill — it contains the full platform context and will always
  help produce better, more consistent output.
---

# Architect.NET — Platform Skill

## Platform Overview

Architect.NET is a browser-based gamified learning platform that teaches C# developers
software architecture through interactive refactoring challenges. Players are given poorly
written C# codebases and must refactor them using SOLID principles and GoF design patterns.
Scoring is based on **Code Health Metrics** (structural quality), not execution speed.

**Core Differentiator:** The game uses the Roslyn API to analyze C# code as an Abstract
Syntax Tree (AST) rather than running I/O tests. This enables structural scoring — detecting
coupling, cyclomatic complexity, DRY violations, and pattern implementation.

**The Curveball Mechanic:** After refactoring, a new requirement is injected (e.g., "add
Apple Pay support"). If the player applied Open/Closed Principle correctly, the change is
trivial. If not, they must rewrite large portions — demonstrating *why* good architecture
matters through consequence.

---

## Architecture & Tech Stack

| Layer | Technology | Purpose |
|---|---|---|
| Code Editor | Monaco Editor (VS Code engine) | Browser-based C# editing with IntelliSense |
| Code Analysis | Roslyn API (Microsoft.CodeAnalysis) | AST parsing, structural scoring |
| Backend | ASP.NET Core Web API | Challenge delivery, score storage, user progress |
| Frontend | Blazor WebAssembly or React | Game UI, skill trees, leaderboards |
| Database | PostgreSQL + EF Core | Users, scores, challenge metadata |
| Auth | ASP.NET Identity / JWT | User accounts |

---

## Challenge Structure

Every challenge follows this schema:

```csharp
public class Challenge
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Briefing { get; set; }          // The "ticket" description
    public string InitialCode { get; set; }        // The spaghetti C# to refactor
    public string Phase2Requirement { get; set; }  // The Curveball injected after Phase 1
    public List<AnalyzerRule> ScoringRules { get; set; }
    public ChallengeCategory Category { get; set; }
    public DifficultyLevel Difficulty { get; set; }
}

public class AnalyzerRule
{
    public string RuleId { get; set; }
    public string Description { get; set; }
    public int PointValue { get; set; }           // Positive = reward, Negative = penalty
    public AnalyzerSeverity Severity { get; set; }
}
```

---

## Roslyn Scoring Engine

This is the platform's core innovation. All scoring is done via custom Roslyn Analyzers
that inspect the player's code structurally, not functionally.

### Key Checks to Implement

**Coupling Detection (DIP violations)**
```csharp
// Detect: new ConcreteClass() inside another class body
// Signal: Tight coupling, loses points
var objectCreations = root.DescendantNodes()
    .OfType<ObjectCreationExpressionSyntax>();
```

**Interface Usage (DIP compliance)**
```csharp
// Reward: constructor parameters typed as interfaces (IFoo, not FooImpl)
var ctorParams = constructor.ParameterList.Parameters
    .Where(p => p.Type.ToString().StartsWith("I"));
```

**Cyclomatic Complexity (KISS)**
```csharp
// Count: if/else, switch cases, loops, ternaries
// Penalize: complexity > 10 per method
```

**DRY Violation Detection**
```csharp
// Detect: near-identical method bodies (hash or token-compare)
// Signal: code duplication
```

**SRP Violation (class too large)**
```csharp
// Penalize: classes with > N methods AND spanning multiple unrelated concerns
var methods = classDecl.Members.OfType<MethodDeclarationSyntax>();
```

**Pattern Recognition**
- Factory Pattern: Look for static `Create()` methods returning base types/interfaces
- Builder Pattern: Fluent method chains returning `this`
- Repository Pattern: Interface + implementation with CRUD method signatures
- Strategy Pattern: Interface injection + swappable implementations

### Scoring Pipeline

```
Player Submits Code
        ↓
Parse with CSharpSyntaxTree.ParseText()
        ↓
Run each AnalyzerRule against SyntaxTree
        ↓
Aggregate: BaseScore + Rewards - Penalties
        ↓
Phase 2 Curveball Injected
        ↓
Re-evaluate: measure lines changed vs. predicted (if OCP applied → minimal diff)
        ↓
Final Score = Phase1Score + Phase2AdaptabilityBonus
```

---

## Game Modes

### 1. Defuse the Monolith
- **Principle:** Single Responsibility Principle (SRP)
- **Task:** Break a God Class into cohesive smaller classes
- **Timer:** Yes
- **Score:** Based on number of distinct responsibilities correctly separated

### 2. The Factory Forge
- **Principle:** Factory / Builder patterns (Creational GoF)
- **Task:** Replace scattered `new` calls with a Factory or Builder
- **Score:** Based on detection of correct pattern structure in AST

### 3. Dependency Tetris
- **Principle:** Dependency Inversion (DIP) + Dependency Injection
- **Task:** Replace `new ConcreteClass()` with constructor-injected interfaces
- **Visual:** Classes shown as coupled/uncoupled blocks
- **Score:** Coupling score delta between submission and original

### 4. Open Season (Advanced)
- **Principle:** Open/Closed Principle
- **Task:** Refactor payment processor — then Curveball adds new payment method
- **Score:** Lines changed in Phase 2 (fewer = higher score)

---

## Progression System

```
Skill Tree Branches:
├── Creational Patterns (unlock first)
│   ├── Factory Method
│   ├── Abstract Factory
│   └── Builder
├── Structural Patterns
│   ├── Adapter
│   ├── Decorator
│   └── Facade
├── Behavioral Patterns (unlock after Structural)
│   ├── Strategy
│   ├── Observer
│   └── Command
└── SOLID Mastery (unlock after all pattern branches)
    ├── SRP Expert
    ├── OCP Expert
    └── DIP Expert
```

**Unlockables:**
- Code Smells Radar: highlights violations in real-time as you type
- Ghost Mode: shows optimal solution's AST shape alongside yours
- Time Attack variants of completed challenges

---

## Milestone 1 — MVP (Target: 4–6 weeks)

The goal is ONE fully working challenge end-to-end. No auth, no leaderboard, no skill tree.

### Deliverables

**Week 1–2: Roslyn Scoring Spike**
- [ ] Console app that parses a hardcoded C# string
- [ ] Detects direct instantiation (`new ConcreteClass()`)
- [ ] Detects interface-typed constructor parameters
- [ ] Outputs coupling score as JSON
- [ ] Unit tested with XUnit

**Week 3: Challenge #1 Content**
- [ ] Write the "Payment Processor" spaghetti class (Phase 1 code)
- [ ] Write the Curveball: "Add Apple Pay"
- [ ] Define scoring rules (5–7 analyzer checks)
- [ ] Write the model answer for validation

**Week 4: Web Shell**
- [ ] ASP.NET Core API: `POST /challenges/{id}/submit` → returns score JSON
- [ ] Monaco Editor embedded in a minimal Blazor or HTML page
- [ ] Score displayed after submission (no persistence needed yet)

**Week 5–6: Polish + Share**
- [ ] Curveball reveal animation (Phase 1 → Phase 2 transition)
- [ ] Score breakdown UI (which rules passed/failed)
- [ ] Deploy to Azure App Service or Fly.io (free tier)
- [ ] Write LinkedIn post: "I built a tool that scores your C# architecture — here's how"

### Success Criteria for Milestone 1
- A developer can paste refactored C# into the editor
- The Roslyn engine correctly rewards/penalizes based on structure
- The Curveball fires and the Phase 2 score reflects adaptability
- It is publicly accessible via URL

---

## Content Writing Guide (Challenges)

When writing spaghetti code for a challenge, apply these anti-patterns deliberately:

1. **God Class**: one class does everything (data access + business logic + formatting)
2. **Hard dependencies**: `var repo = new SqlUserRepository()` inside business logic
3. **Magic strings/numbers**: `if (paymentType == "visa")` scattered everywhere
4. **Duplicate logic**: same validation block copy-pasted 3 times
5. **No interfaces**: all types are concrete, nothing is injectable

The initial code must *work* (pass basic logic tests) but be structurally broken.

---

## LinkedIn / Build-in-Public Strategy

Post cadence tied to each milestone deliverable:
- **Post 1:** "The problem I'm solving" — the gap between LeetCode and real architecture skills
- **Post 2:** "How Roslyn lets you analyze C# as a syntax tree" (technical deep-dive)
- **Post 3:** "The Curveball mechanic — why I think this is the key to teaching OCP"
- **Post 4:** Demo GIF of working MVP
- **Post 5:** "What I learned building a code analysis engine from scratch"

Tag: #dotnet #csharp #softwarearchitecture #buildinpublic #cleancode

---

## Roslyn Learning Path

### Recommended Order
1. **Syntax Analysis (start here)** — https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/get-started/syntax-analysis
   - Covers: `CSharpSyntaxTree.ParseText()`, tree traversal, node types
   - What you need from it: walking `DescendantNodes()`, casting to specific syntax types

2. **Semantic Analysis (later)** — https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/get-started/semantic-analysis
   - Covers: Symbol API, type resolution, `Compilation` class
   - What you need from it: confirming a parameter type IS an interface, not just named like one

3. **Write your first analyzer** — https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix
   - Closest to the scoring engine; covers `DiagnosticAnalyzer`, registering actions

### Key Distinction: Syntax vs. Semantic API
- **Syntax API** = structure of code (what's written). Sufficient for Week 1–2 spike.
  - Detects: `new ConcreteClass()` exists, constructor has parameters, method length
- **Semantic API** = meaning of code (what types actually are). Needed for precision later.
  - Detects: that parameter typed `IFoo` truly resolves to an interface, not a class named `IFoo`

For Milestone 1, Syntax API alone is enough. Don't reach for Semantic API prematurely.

### Essential Tool
**Roslyn Quoter** — https://roslynquoter.azurewebsites.net/
Paste any C# snippet → see the exact AST node types and tree structure Roslyn produces.
Use this whenever you're unsure what node type to query (e.g., is it `ObjectCreationExpressionSyntax` or `ImplicitObjectCreationExpressionSyntax`?).

---

## Reference: Key Roslyn Packages

```xml
<PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="4.*" />
<PackageReference Include="Microsoft.CodeAnalysis.Analyzers" Version="3.*" />
```

Key namespaces:
- `Microsoft.CodeAnalysis.CSharp.Syntax` — AST node types
- `Microsoft.CodeAnalysis.CSharp` — `CSharpSyntaxTree`, `CSharpCompilation`
- `Microsoft.CodeAnalysis.Diagnostics` — `DiagnosticAnalyzer` base class

---

## Common Pitfalls to Avoid

1. **Overfitting analyzers** — Don't require one specific refactoring approach. Reward the
   *principle* (e.g., "an interface is used"), not the exact class name.
2. **False positives** — Test each analyzer against 5+ valid refactoring styles before
   shipping a challenge.
3. **Building UI before the engine** — The Roslyn scoring must work correctly first.
   A beautiful UI on top of a broken scorer destroys trust.
4. **Scope creep** — No auth, no leaderboard, no multiplayer until Milestone 2.