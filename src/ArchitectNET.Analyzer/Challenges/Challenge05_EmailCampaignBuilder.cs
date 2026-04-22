using ArchitectNET.Analyzer.Analyzers;
using ArchitectNET.Analyzer.Models;

namespace ArchitectNET.Analyzer.Challenges;

/// <summary>
/// Challenge #5 — "Blueprint Mode: The Email Campaign Builder"
///
/// Players receive an EmailCampaign class constructed via a sprawling constructor
/// with 8+ parameters and inconsistent optional fields set via direct property
/// mutation after construction. Phase 1: Apply the Builder pattern.
/// Curveball: "Add A/B subject line testing" — a single builder method addition.
/// </summary>
public static class Challenge05_EmailCampaignBuilder
{
    public static Challenge Create() => new()
    {
        Id = "challenge-05-email-campaign-builder",
        Title = "Blueprint Mode: The Email Campaign Builder",
        Category = ChallengeCategory.Creational,
        Difficulty = DifficultyLevel.Intermediate,

        Briefing = """
            ## Your Ticket 🎫

            MarketingOS builds `EmailCampaign` objects before dispatching them.
            The current code calls a constructor with 8 parameters — half of which
            are optional — and then sets properties directly after construction.
            Callers get it wrong constantly: null reference crashes, wrong
            parameter order, partially-constructed campaigns sent by accident.

            The team lead calls it "a construction nightmare."

            **Your mission:**
            Refactor `EmailCampaign` construction using the **Builder Pattern**:
            1. Create an `EmailCampaignBuilder` class with fluent setter methods
               (`WithSubject(...)`, `WithBody(...)`, `WithRecipients(...)`, etc.)
               that each return `this` (fluent interface)
            2. Add a `Build()` method that validates required fields and returns
               a fully constructed `EmailCampaign`
            3. The `EmailCampaign` constructor should be private or internal —
               only `EmailCampaignBuilder.Build()` should produce instances
            4. `CampaignDispatcher` must use the builder, not `new EmailCampaign(...)`

            You'll be scored on *structure*, not runtime behavior.
            """,

        InitialCode = """
            using System;
            using System.Collections.Generic;

            public class EmailCampaign
            {
                public string Subject { get; set; } = string.Empty;
                public string Body { get; set; } = string.Empty;
                public List<string> Recipients { get; set; } = [];
                public string SenderName { get; set; } = string.Empty;
                public string SenderEmail { get; set; } = string.Empty;
                public string? ReplyTo { get; set; }
                public bool TrackOpens { get; set; }
                public bool TrackClicks { get; set; }
                public DateTime? ScheduledAt { get; set; }
            }

            public class CampaignDispatcher
            {
                public void Dispatch(string campaignType)
                {
                    EmailCampaign campaign;

                    if (campaignType == "welcome")
                    {
                        campaign = new EmailCampaign();
                        campaign.Subject = "Welcome to the platform!";
                        campaign.Body = "<h1>Welcome!</h1><p>Thanks for joining.</p>";
                        campaign.Recipients = ["new-users@list.io"];
                        campaign.SenderName = "The Team";
                        campaign.SenderEmail = "noreply@company.com";
                        campaign.TrackOpens = true;
                        campaign.TrackClicks = true;
                    }
                    else if (campaignType == "promo")
                    {
                        campaign = new EmailCampaign();
                        campaign.Subject = "Exclusive offer inside!";
                        campaign.Body = "<h1>50% OFF</h1><p>This week only.</p>";
                        campaign.Recipients = ["subscribers@list.io"];
                        campaign.SenderName = "Marketing";
                        campaign.SenderEmail = "promos@company.com";
                        campaign.ReplyTo = "support@company.com";
                        campaign.TrackOpens = true;
                        campaign.TrackClicks = true;
                        campaign.ScheduledAt = DateTime.UtcNow.AddDays(1);
                    }
                    else
                    {
                        throw new ArgumentException($"Unknown campaign type: {campaignType}");
                    }

                    Console.WriteLine($"[DISPATCH] Sending '{campaign.Subject}' to {campaign.Recipients.Count} list(s)");
                }
            }
            """,

        Phase2Requirement = """
            ## 🚨 Curveball: A/B Subject Line Testing!

            The marketing team wants to run A/B tests on subject lines.
            Each campaign should support an optional alternate subject.

            Add `WithAlternateSubject(string subject)` to your builder and
            expose `AlternateSubject` as a nullable property on `EmailCampaign`.

            ```csharp
            var campaign = new EmailCampaignBuilder()
                .WithSubject("Original subject")
                .WithAlternateSubject("Variant B subject")  // ← new
                .WithBody(...)
                .Build();
            ```

            If you implemented the **Builder Pattern**, this is one new method
            on the builder and one new property on `EmailCampaign`.
            `CampaignDispatcher` itself needs no change unless it opts in.

            If construction is still scattered across `CampaignDispatcher`,
            you'll need to touch every construction site.

            **Your Phase 2 score is based on how contained the change is.**
            """,

        ModelAnswer = """
            using System;
            using System.Collections.Generic;

            // ── Product ───────────────────────────────────────────────────────────────

            public class EmailCampaign
            {
                public string Subject { get; private set; } = string.Empty;
                public string Body { get; private set; } = string.Empty;
                public List<string> Recipients { get; private set; } = [];
                public string SenderName { get; private set; } = string.Empty;
                public string SenderEmail { get; private set; } = string.Empty;
                public string? ReplyTo { get; private set; }
                public bool TrackOpens { get; private set; }
                public bool TrackClicks { get; private set; }
                public DateTime? ScheduledAt { get; private set; }
                public string? AlternateSubject { get; private set; } // Phase 2

                private EmailCampaign() { }

                // ── Builder ───────────────────────────────────────────────────────────

                public class Builder
                {
                    private readonly EmailCampaign _campaign = new();

                    public Builder WithSubject(string subject)
                    {
                        _campaign.Subject = subject;
                        return this;
                    }

                    public Builder WithAlternateSubject(string subject) // Phase 2
                    {
                        _campaign.AlternateSubject = subject;
                        return this;
                    }

                    public Builder WithBody(string body)
                    {
                        _campaign.Body = body;
                        return this;
                    }

                    public Builder WithRecipients(params string[] lists)
                    {
                        _campaign.Recipients = [.. lists];
                        return this;
                    }

                    public Builder WithSender(string name, string email)
                    {
                        _campaign.SenderName = name;
                        _campaign.SenderEmail = email;
                        return this;
                    }

                    public Builder WithReplyTo(string email)
                    {
                        _campaign.ReplyTo = email;
                        return this;
                    }

                    public Builder WithTracking(bool opens = true, bool clicks = true)
                    {
                        _campaign.TrackOpens = opens;
                        _campaign.TrackClicks = clicks;
                        return this;
                    }

                    public Builder ScheduledFor(DateTime utcTime)
                    {
                        _campaign.ScheduledAt = utcTime;
                        return this;
                    }

                    public EmailCampaign Build()
                    {
                        if (string.IsNullOrWhiteSpace(_campaign.Subject))
                            throw new InvalidOperationException("Subject is required.");
                        if (string.IsNullOrWhiteSpace(_campaign.Body))
                            throw new InvalidOperationException("Body is required.");
                        if (_campaign.Recipients.Count == 0)
                            throw new InvalidOperationException("At least one recipient list is required.");

                        return _campaign;
                    }
                }
            }

            // ── Consumer ─────────────────────────────────────────────────────────────

            public class CampaignDispatcher
            {
                public void Dispatch(string campaignType)
                {
                    var campaign = campaignType switch
                    {
                        "welcome" => new EmailCampaign.Builder()
                            .WithSubject("Welcome to the platform!")
                            .WithBody("<h1>Welcome!</h1><p>Thanks for joining.</p>")
                            .WithRecipients("new-users@list.io")
                            .WithSender("The Team", "noreply@company.com")
                            .WithTracking()
                            .Build(),

                        "promo" => new EmailCampaign.Builder()
                            .WithSubject("Exclusive offer inside!")
                            .WithBody("<h1>50% OFF</h1><p>This week only.</p>")
                            .WithRecipients("subscribers@list.io")
                            .WithSender("Marketing", "promos@company.com")
                            .WithReplyTo("support@company.com")
                            .WithTracking()
                            .ScheduledFor(DateTime.UtcNow.AddDays(1))
                            .Build(),

                        _ => throw new ArgumentException($"Unknown campaign type: {campaignType}")
                    };

                    Console.WriteLine($"[DISPATCH] Sending '{campaign.Subject}' to {campaign.Recipients.Count} list(s)");
                }
            }
            """,

        ScoringRules =
        [
            new AnalyzerRule
            {
                RuleId = "BUILDER-001",
                Description = "A Builder class exists (named 'Builder', 'EmailCampaignBuilder', or similar)",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasClassMatchingPattern(root, "Builder")
            },
            new AnalyzerRule
            {
                RuleId = "BUILDER-002",
                Description = "Builder has a Build() method that returns EmailCampaign",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasBuilderBuildMethod(root, "EmailCampaign")
            },
            new AnalyzerRule
            {
                RuleId = "BUILDER-003",
                Description = "Builder methods return 'this' — fluent interface implemented",
                PointValue = 15,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasFluentBuilderMethods(root)
            },
            new AnalyzerRule
            {
                RuleId = "BUILDER-004",
                Description = "EmailCampaign has no public setters (immutable after Build)",
                PointValue = 15,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasNoPublicSetters("EmailCampaign", root)
            },
            new AnalyzerRule
            {
                RuleId = "BUILDER-005",
                Description = "CampaignDispatcher uses the builder, not direct property assignment",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => !RuleChecks.HasDirectPropertyAssignmentInClass("CampaignDispatcher", root,
                    ["Subject", "Body", "Recipients", "SenderName", "SenderEmail"])
            },
            new AnalyzerRule
            {
                RuleId = "COUP-001",
                Description = "Penalty: EmailCampaign properties are still publicly settable (mutable product)",
                PointValue = -10,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasPublicSetters("EmailCampaign", root)
            },
        ]
    };
}
