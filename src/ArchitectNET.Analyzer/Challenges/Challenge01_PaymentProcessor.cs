using ArchitectNET.Analyzer.Analyzers;
using ArchitectNET.Analyzer.Models;

namespace ArchitectNET.Analyzer.Challenges;

/// <summary>
/// Challenge #1 — "Open Season: The Payment Processor"
///
/// Players receive a hard-coded, switch-heavy PaymentProcessor god method.
/// Phase 1: Refactor using DIP + OCP (extract IPaymentGateway, inject it).
/// Curveball: "Add Apple Pay" — if OCP was applied, this is a 1-file change.
/// </summary>
public static class Challenge01_PaymentProcessor
{
    public static Challenge Create() => new()
    {
        Id = "challenge-01-payment-processor",
        Title = "Open Season: The Payment Processor",
        Category = ChallengeCategory.SOLID,
        Difficulty = DifficultyLevel.Beginner,

        Briefing = """
            ## Your Ticket 🎫

            You've just joined FinTech Co. and inherited the payment processing code.
            It "works" — but every time a new payment method is added, someone breaks
            existing ones. The team is afraid to touch it.

            **Your mission:**
            Refactor `PaymentProcessor` so that:
            1. Adding a new payment method never requires touching existing code
            2. The processor doesn't depend on concrete gateway classes
            3. Logging and persistence are injected, not hard-coded

            The code must still handle Visa, Mastercard, and PayPal correctly.
            You'll be scored on *structure*, not runtime behavior.
            """,

        InitialCode = """
            using System;

            public class FileLogger
            {
                public void Log(string message) => Console.WriteLine($"[LOG] {message}");
            }

            public class SqlPaymentRepository
            {
                public void Save(string type, decimal amount) =>
                    Console.WriteLine($"[DB] Saved {type}: {amount:C}");
            }

            public class VisaGateway
            {
                public void Charge(decimal amount) =>
                    Console.WriteLine($"[VISA] Charged {amount:C}");
            }

            public class MastercardGateway
            {
                public void Charge(decimal amount) =>
                    Console.WriteLine($"[MC] Charged {amount:C}");
            }

            public class PayPalGateway
            {
                public void Charge(decimal amount) =>
                    Console.WriteLine($"[PAYPAL] Charged {amount:C}");
            }

            public class PaymentProcessor
            {
                public void ProcessPayment(string type, decimal amount)
                {
                    var logger = new FileLogger();
                    var db = new SqlPaymentRepository();

                    if (type == "visa")
                    {
                        var gateway = new VisaGateway();
                        gateway.Charge(amount);
                        logger.Log($"Visa charged {amount}");
                        db.Save(type, amount);
                    }
                    else if (type == "mastercard")
                    {
                        var gateway = new MastercardGateway();
                        gateway.Charge(amount);
                        logger.Log($"Mastercard charged {amount}");
                        db.Save(type, amount);
                    }
                    else if (type == "paypal")
                    {
                        var gateway = new PayPalGateway();
                        gateway.Charge(amount);
                        logger.Log($"PayPal charged {amount}");
                        db.Save(type, amount);
                    }
                    else
                    {
                        throw new Exception("Unknown payment type");
                    }
                }
            }
            """,

        Phase2Requirement = """
            ## 🚨 Curveball: Apple Pay is Live!

            FinTech Co. just signed a deal with Apple. You need to add Apple Pay support
            by end of day.

            ```
            public class ApplePayGateway
            {
                public void Charge(decimal amount) =>
                    Console.WriteLine($"[APPLEPAY] Charged {amount:C}");
            }
            ```

            If you applied **Open/Closed Principle** in Phase 1, this should require
            adding a single new class — nothing else changes.

            If `PaymentProcessor` still has `if/else` branching on payment type,
            you'll need to rewrite large chunks of it now.

            **Your Phase 2 score is based on how few lines you change in existing files.**
            """,

        ModelAnswer = """
            using System;

            // ── Abstractions ─────────────────────────────────────────────────────────

            public interface IPaymentGateway
            {
                void Charge(decimal amount);
            }

            public interface ILogger
            {
                void Log(string message);
            }

            public interface IPaymentRepository
            {
                void Save(string type, decimal amount);
            }

            // ── Concrete Implementations ─────────────────────────────────────────────

            public class FileLogger : ILogger
            {
                public void Log(string message) => Console.WriteLine($"[LOG] {message}");
            }

            public class SqlPaymentRepository : IPaymentRepository
            {
                public void Save(string type, decimal amount) =>
                    Console.WriteLine($"[DB] Saved {type}: {amount:C}");
            }

            public class VisaGateway : IPaymentGateway
            {
                public void Charge(decimal amount) =>
                    Console.WriteLine($"[VISA] Charged {amount:C}");
            }

            public class MastercardGateway : IPaymentGateway
            {
                public void Charge(decimal amount) =>
                    Console.WriteLine($"[MC] Charged {amount:C}");
            }

            public class PayPalGateway : IPaymentGateway
            {
                public void Charge(decimal amount) =>
                    Console.WriteLine($"[PAYPAL] Charged {amount:C}");
            }

            // Phase 2: only THIS class is added — nothing above changes
            public class ApplePayGateway : IPaymentGateway
            {
                public void Charge(decimal amount) =>
                    Console.WriteLine($"[APPLEPAY] Charged {amount:C}");
            }

            // ── Processor: no concrete gateway knowledge ─────────────────────────────

            public class PaymentProcessor
            {
                private readonly IPaymentGateway _gateway;
                private readonly ILogger _logger;
                private readonly IPaymentRepository _repository;

                public PaymentProcessor(
                    IPaymentGateway gateway,
                    ILogger logger,
                    IPaymentRepository repository)
                {
                    _gateway = gateway;
                    _logger = logger;
                    _repository = repository;
                }

                public void ProcessPayment(string type, decimal amount)
                {
                    _gateway.Charge(amount);
                    _logger.Log($"{type} charged {amount}");
                    _repository.Save(type, amount);
                }
            }
            """,

        ScoringRules =
        [
            new AnalyzerRule
            {
                RuleId = "DIP-001",
                Description = "PaymentProcessor uses IPaymentGateway (interface injection in constructor)",
                PointValue = 25,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasInterfaceInjectionInClass("PaymentProcessor", root, prefix: "I", paramHint: "gateway")
            },
            new AnalyzerRule
            {
                RuleId = "DIP-002",
                Description = "Logger dependency is injected as an interface (ILogger or similar)",
                PointValue = 15,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasInterfaceInjectionInClass("PaymentProcessor", root, prefix: "I", paramHint: "logger")
            },
            new AnalyzerRule
            {
                RuleId = "DIP-003",
                Description = "Repository dependency is injected as an interface",
                PointValue = 15,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasInterfaceInjectionInClass("PaymentProcessor", root, prefix: "I", paramHint: "repo")
            },
            new AnalyzerRule
            {
                RuleId = "OCP-001",
                Description = "No if/else or switch branching on payment type inside PaymentProcessor",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => !RuleChecks.HasBranchingOnKeyword("PaymentProcessor", root, "type")
            },
            new AnalyzerRule
            {
                RuleId = "COUP-001",
                Description = "Penalty: direct 'new ConcreteGateway()' instantiation inside PaymentProcessor",
                PointValue = -15,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasDirectInstantiationInClass("PaymentProcessor", root, ["VisaGateway", "MastercardGateway", "PayPalGateway", "ApplePayGateway"])
            },
            new AnalyzerRule
            {
                RuleId = "COUP-002",
                Description = "Penalty: direct 'new FileLogger()' or 'new SqlPaymentRepository()' inside PaymentProcessor",
                PointValue = -10,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasDirectInstantiationInClass("PaymentProcessor", root, ["FileLogger", "SqlPaymentRepository"])
            },
            new AnalyzerRule
            {
                RuleId = "SRP-001",
                Description = "PaymentProcessor has a single public method (ProcessPayment) — focused responsibility",
                PointValue = 10,
                Severity = AnalyzerSeverity.Info,
                Evaluator = root => RuleChecks.HasSinglePublicMethod("PaymentProcessor", root)
            }
        ]
    };
}
