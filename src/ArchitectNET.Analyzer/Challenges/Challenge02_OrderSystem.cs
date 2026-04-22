using ArchitectNET.Analyzer.Analyzers;
using ArchitectNET.Analyzer.Models;

namespace ArchitectNET.Analyzer.Challenges;

/// <summary>
/// Challenge #2 — "Defuse the Monolith: The Order System"
///
/// Players receive an OrderManager God Class that handles validation, pricing,
/// inventory, notifications, and persistence all in one bloated class.
/// Phase 1: Apply SRP — split into cohesive, single-responsibility classes.
/// Curveball: "Add SMS notifications" — if SRP was applied, only the
/// notification concern needs to change.
/// </summary>
public static class Challenge02_OrderSystem
{
    public static Challenge Create() => new()
    {
        Id = "challenge-02-order-system",
        Title = "Defuse the Monolith: The Order System",
        Category = ChallengeCategory.SOLID,
        Difficulty = DifficultyLevel.Beginner,

        Briefing = """
            ## Your Ticket 🎫

            Welcome to ShopCo. The `OrderManager` class has been growing for 3 years.
            It now validates orders, calculates pricing, updates inventory, sends email
            confirmations, and saves to the database — all in one 200-line monster.

            Every feature request touches `OrderManager`. Bugs in pricing break
            notifications. Tests are impossible to write without a database.

            **Your mission:**
            Refactor `OrderManager` so that each responsibility lives in its own class:
            1. **Validation** — Is the order valid? Sufficient stock?
            2. **Pricing** — Calculate totals, discounts, tax
            3. **Inventory** — Update stock levels
            4. **Notification** — Notify the customer
            5. **Persistence** — Save the order record

            `OrderManager` should orchestrate these, not implement them.
            You'll be scored on *structure*, not runtime behavior.
            """,

        InitialCode = """
            using System;
            using System.Collections.Generic;

            public class OrderManager
            {
                private static readonly Dictionary<string, int> _stock = new()
                {
                    ["SKU-001"] = 50,
                    ["SKU-002"] = 10,
                    ["SKU-003"] = 0,
                };

                private static readonly Dictionary<string, decimal> _prices = new()
                {
                    ["SKU-001"] = 29.99m,
                    ["SKU-002"] = 99.00m,
                    ["SKU-003"] = 14.50m,
                };

                public void PlaceOrder(string customerId, string sku, int quantity)
                {
                    // ── Validation ───────────────────────────────────────────────
                    if (string.IsNullOrWhiteSpace(customerId))
                        throw new ArgumentException("Customer ID is required.");

                    if (string.IsNullOrWhiteSpace(sku))
                        throw new ArgumentException("SKU is required.");

                    if (quantity <= 0)
                        throw new ArgumentException("Quantity must be positive.");

                    if (!_stock.ContainsKey(sku))
                        throw new InvalidOperationException($"Unknown SKU: {sku}");

                    if (_stock[sku] < quantity)
                        throw new InvalidOperationException($"Insufficient stock for {sku}.");

                    // ── Pricing ──────────────────────────────────────────────────
                    var unitPrice = _prices[sku];
                    var subtotal = unitPrice * quantity;
                    var discount = subtotal > 200m ? subtotal * 0.10m : 0m;
                    var taxRate = 0.08m;
                    var tax = (subtotal - discount) * taxRate;
                    var total = subtotal - discount + tax;

                    // ── Inventory ────────────────────────────────────────────────
                    _stock[sku] -= quantity;
                    Console.WriteLine($"[INVENTORY] Stock for {sku} updated to {_stock[sku]}.");

                    // ── Notification ─────────────────────────────────────────────
                    Console.WriteLine($"[EMAIL] Sending confirmation to customer {customerId}.");
                    Console.WriteLine($"[EMAIL] Order: {quantity}x {sku} = {total:C} (tax: {tax:C})");

                    // ── Persistence ──────────────────────────────────────────────
                    var orderId = Guid.NewGuid().ToString("N")[..8].ToUpper();
                    Console.WriteLine($"[DB] Saved order #{orderId}: {customerId} → {sku} x{quantity} = {total:C}");
                }
            }
            """,

        Phase2Requirement = """
            ## 🚨 Curveball: SMS Notifications Required!

            ShopCo's marketing team just purchased an SMS gateway license.
            All order confirmations must now be sent via SMS **in addition to** email.

            ```csharp
            public class SmsNotifier
            {
                public void Send(string customerId, string message) =>
                    Console.WriteLine($"[SMS] → {customerId}: {message}");
            }
            ```

            If you extracted a dedicated **notification concern** in Phase 1 (e.g., an
            `IOrderNotifier` interface or a `NotificationService` class), adding SMS
            requires creating one new class — no other changes.

            If all notification logic is still inside `OrderManager`, you'll need to
            modify the monolith again.

            **Your Phase 2 score is based on how isolated your notification code is.**
            """,

        ModelAnswer = """
            using System;
            using System.Collections.Generic;

            // ── Abstractions ─────────────────────────────────────────────────────────

            public interface IOrderValidator
            {
                void Validate(string customerId, string sku, int quantity);
            }

            public interface IPricingService
            {
                decimal CalculateTotal(string sku, int quantity);
            }

            public interface IInventoryService
            {
                void Deduct(string sku, int quantity);
            }

            public interface IOrderNotifier
            {
                void Notify(string customerId, string sku, int quantity, decimal total);
            }

            public interface IOrderRepository
            {
                void Save(string customerId, string sku, int quantity, decimal total);
            }

            // ── Implementations ───────────────────────────────────────────────────────

            public class OrderValidator : IOrderValidator
            {
                private readonly Dictionary<string, int> _stock;
                public OrderValidator(Dictionary<string, int> stock) => _stock = stock;

                public void Validate(string customerId, string sku, int quantity)
                {
                    if (string.IsNullOrWhiteSpace(customerId))
                        throw new ArgumentException("Customer ID is required.");
                    if (string.IsNullOrWhiteSpace(sku))
                        throw new ArgumentException("SKU is required.");
                    if (quantity <= 0)
                        throw new ArgumentException("Quantity must be positive.");
                    if (!_stock.ContainsKey(sku))
                        throw new InvalidOperationException($"Unknown SKU: {sku}");
                    if (_stock[sku] < quantity)
                        throw new InvalidOperationException($"Insufficient stock for {sku}.");
                }
            }

            public class PricingService : IPricingService
            {
                private readonly Dictionary<string, decimal> _prices;
                public PricingService(Dictionary<string, decimal> prices) => _prices = prices;

                public decimal CalculateTotal(string sku, int quantity)
                {
                    var subtotal = _prices[sku] * quantity;
                    var discount = subtotal > 200m ? subtotal * 0.10m : 0m;
                    var tax = (subtotal - discount) * 0.08m;
                    return subtotal - discount + tax;
                }
            }

            public class InventoryService : IInventoryService
            {
                private readonly Dictionary<string, int> _stock;
                public InventoryService(Dictionary<string, int> stock) => _stock = stock;

                public void Deduct(string sku, int quantity)
                {
                    _stock[sku] -= quantity;
                    Console.WriteLine($"[INVENTORY] Stock for {sku} updated to {_stock[sku]}.");
                }
            }

            public class EmailNotifier : IOrderNotifier
            {
                public void Notify(string customerId, string sku, int quantity, decimal total)
                {
                    Console.WriteLine($"[EMAIL] Sending confirmation to customer {customerId}.");
                    Console.WriteLine($"[EMAIL] Order: {quantity}x {sku} = {total:C}");
                }
            }

            public class OrderRepository : IOrderRepository
            {
                public void Save(string customerId, string sku, int quantity, decimal total)
                {
                    var orderId = Guid.NewGuid().ToString("N")[..8].ToUpper();
                    Console.WriteLine($"[DB] Saved order #{orderId}: {customerId} → {sku} x{quantity} = {total:C}");
                }
            }

            // ── Orchestrator ──────────────────────────────────────────────────────────

            public class OrderManager
            {
                private readonly IOrderValidator _validator;
                private readonly IPricingService _pricing;
                private readonly IInventoryService _inventory;
                private readonly IOrderNotifier _notifier;
                private readonly IOrderRepository _repository;

                public OrderManager(
                    IOrderValidator validator,
                    IPricingService pricing,
                    IInventoryService inventory,
                    IOrderNotifier notifier,
                    IOrderRepository repository)
                {
                    _validator = validator;
                    _pricing = pricing;
                    _inventory = inventory;
                    _notifier = notifier;
                    _repository = repository;
                }

                public void PlaceOrder(string customerId, string sku, int quantity)
                {
                    _validator.Validate(customerId, sku, quantity);
                    var total = _pricing.CalculateTotal(sku, quantity);
                    _inventory.Deduct(sku, quantity);
                    _notifier.Notify(customerId, sku, quantity, total);
                    _repository.Save(customerId, sku, quantity, total);
                }
            }
            """,

        ScoringRules =
        [
            new AnalyzerRule
            {
                RuleId = "SRP-001",
                Description = "OrderManager delegates validation (no validation logic inside it)",
                PointValue = 15,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => !RuleChecks.HasValidationLogicInClass("OrderManager", root)
            },
            new AnalyzerRule
            {
                RuleId = "SRP-002",
                Description = "OrderManager delegates pricing (no arithmetic inside it)",
                PointValue = 15,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => !RuleChecks.HasArithmeticInClass("OrderManager", root)
            },
            new AnalyzerRule
            {
                RuleId = "SRP-003",
                Description = "OrderManager delegates inventory updates (no stock mutation inside it)",
                PointValue = 10,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => !RuleChecks.HasDirectInstantiationInClass("OrderManager", root, ["Dictionary"])
            },
            new AnalyzerRule
            {
                RuleId = "SRP-004",
                Description = "Notification extracted into a separate class or interface",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => RuleChecks.HasSeparateClassWithLiterals(root, "OrderManager", "EMAIL", "SMS", "PUSH", "Notif")
            },
            new AnalyzerRule
            {
                RuleId = "SRP-005",
                Description = "Persistence extracted into a separate class or interface",
                PointValue = 10,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasSeparateClassWithLiterals(root, "OrderManager", "DB", "Save", "Saved")
            },
            new AnalyzerRule
            {
                RuleId = "DIP-001",
                Description = "OrderManager receives dependencies via constructor (not new'd internally)",
                PointValue = 20,
                Severity = AnalyzerSeverity.Error,
                Evaluator = root => !RuleChecks.HasDirectInstantiationInClass("OrderManager", root, ["OrderValidator", "PricingService", "InventoryService", "EmailNotifier", "SmsNotifier", "OrderRepository"])
            },
            new AnalyzerRule
            {
                RuleId = "DIP-002",
                Description = "Constructor parameters are interface-typed (IFoo, not FooImpl)",
                PointValue = 10,
                Severity = AnalyzerSeverity.Warning,
                Evaluator = root => RuleChecks.HasAllInterfaceTypedConstructorParams("OrderManager", root)
            },
        ]
    };
}
