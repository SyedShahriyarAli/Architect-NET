using ArchitectNET.Analyzer.Analyzers;
using ArchitectNET.Analyzer.Models;

namespace ArchitectNET.Analyzer.Challenges;

/// <summary>
/// Challenge #3 — "The Factory Forge: Notification System"
///
/// Players receive a notification system with scattered `new` calls creating
/// concrete notifiers. Phase 1: Replace with a Factory or Abstract Factory.
/// Curveball: "Add Push Notification" — a single new concrete + factory entry.
/// </summary>
public static class Challenge03_NotificationFactory
{
    public static Challenge Create() => new()
    {
        Id = "challenge-03-notification-factory",
        Title = "The Factory Forge: Notification System",
        Category = ChallengeCategory.Creational,
        Difficulty = DifficultyLevel.Intermediate,

        Briefing = """
            ## Your Ticket 🎫

            AlertHub sends user notifications via Email, SMS, or Slack.
            The current code creates notifiers with `new` scattered across
            the codebase — every caller must know which class to instantiate.

            When a new channel is added, every call site must be updated.
            Tests can't swap in fake notifiers because nothing is abstracted.

            **Your mission:**
            Introduce the **Factory Method** or **Abstract Factory** pattern:
            1. Define an `INotifier` interface with a `Send(string to, string message)` method
            2. Create concrete implementations: `EmailNotifier`, `SmsNotifier`, `SlackNotifier`
            3. Create a `NotifierFactory` with a static `Create(string channel)` method
               that returns the correct `INotifier` — callers never use `new`
            4. `AlertService` must use the factory, never instantiate notifiers directly

            You'll be scored on *structure*, not runtime behavior.
            """,

        InitialCode = """
            using System;

            public class EmailNotifier
            {
                public void Send(string to, string message) =>
                    Console.WriteLine($"[EMAIL] → {to}: {message}");
            }

            public class SmsNotifier
            {
                public void Send(string to, string message) =>
                    Console.WriteLine($"[SMS] → {to}: {message}");
            }

            public class SlackNotifier
            {
                public void Send(string to, string message) =>
                    Console.WriteLine($"[SLACK] → #{to}: {message}");
            }

            public class AlertService
            {
                public void SendAlert(string channel, string recipient, string message)
                {
                    if (channel == "email")
                    {
                        var notifier = new EmailNotifier();
                        notifier.Send(recipient, message);
                    }
                    else if (channel == "sms")
                    {
                        var notifier = new SmsNotifier();
                        notifier.Send(recipient, message);
                    }
                    else if (channel == "slack")
                    {
                        var notifier = new SlackNotifier();
                        notifier.Send(recipient, message);
                    }
                    else
                    {
                        throw new ArgumentException($"Unknown channel: {channel}");
                    }
                }
            }
            """,

        Phase2Requirement = """
            ## 🚨 Curveball: Push Notifications Are Live!

            AlertHub just integrated Firebase Cloud Messaging.
            Add a `PushNotifier` channel.

            ```csharp
            public class PushNotifier : INotifier
            {
                public void Send(string to, string message) =>
                    Console.WriteLine($"[PUSH] → {to}: {message}");
            }
            ```

            If you implemented a **Factory** in Phase 1, you only need to:
            1. Create `PushNotifier`
            2. Add one `case "push"` in your factory

            `AlertService` itself should not change at all.

            If `AlertService` still has `if/else` branching on the channel,
            you'll need to touch it again — and every future channel will too.

            **Your Phase 2 score reflects how few existing files you had to modify.**
            """,

        ModelAnswer = """
            using System;

            // ── Abstraction ───────────────────────────────────────────────────────────

            public interface INotifier
            {
                void Send(string to, string message);
            }

            // ── Concrete Notifiers ────────────────────────────────────────────────────

            public class EmailNotifier : INotifier
            {
                public void Send(string to, string message) =>
                    Console.WriteLine($"[EMAIL] → {to}: {message}");
            }

            public class SmsNotifier : INotifier
            {
                public void Send(string to, string message) =>
                    Console.WriteLine($"[SMS] → {to}: {message}");
            }

            public class SlackNotifier : INotifier
            {
                public void Send(string to, string message) =>
                    Console.WriteLine($"[SLACK] → #{to}: {message}");
            }

            // ── Factory ───────────────────────────────────────────────────────────────

            public static class NotifierFactory
            {
                public static INotifier Create(string channel) => channel.ToLower() switch
                {
                    "email" => new EmailNotifier(),
                    "sms"   => new SmsNotifier(),
                    "slack" => new SlackNotifier(),
                    _       => throw new ArgumentException($"Unknown channel: {channel}")
                };
            }

            // ── Consumer ─────────────────────────────────────────────────────────────

            public class AlertService
            {
                public void SendAlert(string channel, string recipient, string message)
                {
                    var notifier = NotifierFactory.Create(channel);
                    notifier.Send(recipient, message);
                }
            }
            """,

        ScoringRules =
        [
            new AnalyzerRule
            {
                RuleId = "FACTORY-001",
                Description = "INotifier interface exists with a Send method",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasInterfaceWithMethod("INotifier", "Send", root)
            },
            new AnalyzerRule
            {
                RuleId = "FACTORY-002",
                Description = "A factory class exists with a static Create method returning INotifier",
                PointValue = 25,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasFactoryClass("NotifierFactory", "Create", "INotifier", root)
            },
            new AnalyzerRule
            {
                RuleId = "FACTORY-003",
                Description = "AlertService uses the factory (no 'new EmailNotifier/SmsNotifier/SlackNotifier' inside it)",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => !RuleChecks.HasDirectInstantiationInClass("AlertService", root, ["EmailNotifier", "SmsNotifier", "SlackNotifier", "PushNotifier"])
            },
            new AnalyzerRule
            {
                RuleId = "OCP-001",
                Description = "AlertService has no if/else or switch branching on channel type",
                PointValue = 20,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => !RuleChecks.HasBranchingOnKeyword("AlertService", root, "channel")
            },
            new AnalyzerRule
            {
                RuleId = "DIP-001",
                Description = "Concrete notifiers implement INotifier",
                PointValue = 15,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasConcreteClassesImplementingInterface("INotifier", root, ["EmailNotifier", "SmsNotifier", "SlackNotifier"])
            },
        ]
    };
}
