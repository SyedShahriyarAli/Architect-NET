using ArchitectNET.Analyzer.Analyzers;
using ArchitectNET.Analyzer.Challenges;
using ArchitectNET.Analyzer.Models;

namespace ArchitectNET.Analyzer.Tests;

public class ChallengeScorerTests
{
    private readonly ChallengeScorer _sut = new();
    private readonly Challenge _challenge = Challenge01_PaymentProcessor.Create();

    // ── Spaghetti code should score poorly ────────────────────────────────────

    // Spaghetti code should fail structural DIP/OCP rules (SRP-001 may still pass
    // if the class happens to have one public method — that's expected and correct).
    [Fact]
    public void Score_SpaghettiCode_FailsStructuralRules()
    {
        var report = _sut.Score(_challenge, _challenge.InitialCode);

        var structuralRuleIds = new[] { "DIP-001", "DIP-002", "DIP-003", "OCP-001" };
        var structuralResults = report.RuleResults.Where(r => structuralRuleIds.Contains(r.Rule.RuleId));
        Assert.All(structuralResults, r => Assert.False(r.Passed, $"Rule {r.Rule.RuleId} should fail on spaghetti code"));
    }

    [Fact]
    public void Score_SpaghettiCode_AppliesPenalties()
    {
        var report = _sut.Score(_challenge, _challenge.InitialCode);

        // COUP-001 and COUP-002 should both fire (gateway + logger/repo instantiations)
        var coup001 = report.RuleResults.Single(r => r.Rule.RuleId == "COUP-001");
        var coup002 = report.RuleResults.Single(r => r.Rule.RuleId == "COUP-002");

        Assert.True(coup001.Passed);   // penalty rule: "passed" = violation found
        Assert.True(coup002.Passed);
        Assert.True(report.TotalScore < 0);
    }

    // ── Model answer should score full marks ──────────────────────────────────

    [Fact]
    public void Score_ModelAnswer_PassesAllRules()
    {
        var report = _sut.Score(_challenge, _challenge.ModelAnswer);

        var positiveRules = report.RuleResults.Where(r => r.Rule.PointValue > 0);
        Assert.All(positiveRules, r => Assert.True(r.Passed, $"Rule {r.Rule.RuleId} should pass: {r.Rule.Description}"));
    }

    [Fact]
    public void Score_ModelAnswer_NoPenalties()
    {
        var report = _sut.Score(_challenge, _challenge.ModelAnswer);

        var penaltyRules = report.RuleResults.Where(r => r.Rule.PointValue < 0);
        Assert.All(penaltyRules, r => Assert.False(r.Passed, $"Penalty rule {r.Rule.RuleId} should not fire on clean code"));
    }

    [Fact]
    public void Score_ModelAnswer_AchievesMaxScore()
    {
        var report = _sut.Score(_challenge, _challenge.ModelAnswer);

        Assert.Equal(report.MaxScore, report.TotalScore);
    }

    // ── Individual rule checks ────────────────────────────────────────────────

    [Fact]
    public void Score_DIP001_PassesWhenIPaymentGatewayInjected()
    {
        const string code = """
            public class PaymentProcessor
            {
                public PaymentProcessor(IPaymentGateway gateway) { }
                public void ProcessPayment(decimal amount) { }
            }
            """;

        var report = _sut.Score(_challenge, code);
        var dip001 = report.RuleResults.Single(r => r.Rule.RuleId == "DIP-001");

        Assert.True(dip001.Passed);
    }

    [Fact]
    public void Score_OCP001_FailsWhenIfElseOnTypePresent()
    {
        const string code = """
            public class PaymentProcessor
            {
                public void ProcessPayment(string type, decimal amount)
                {
                    if (type == "visa") { }
                    else if (type == "mastercard") { }
                }
            }
            """;

        var report = _sut.Score(_challenge, code);
        var ocp001 = report.RuleResults.Single(r => r.Rule.RuleId == "OCP-001");

        Assert.False(ocp001.Passed);
    }

    [Fact]
    public void Score_OCP001_PassesWhenNoBranchingOnType()
    {
        const string code = """
            public class PaymentProcessor
            {
                private readonly IPaymentGateway _gateway;
                public PaymentProcessor(IPaymentGateway gateway) { _gateway = gateway; }
                public void ProcessPayment(decimal amount) { _gateway.Charge(amount); }
            }
            """;

        var report = _sut.Score(_challenge, code);
        var ocp001 = report.RuleResults.Single(r => r.Rule.RuleId == "OCP-001");

        Assert.True(ocp001.Passed);
    }

    [Fact]
    public void Score_SRP001_PassesWhenSinglePublicMethod()
    {
        const string code = """
            public class PaymentProcessor
            {
                public PaymentProcessor(IPaymentGateway gateway) { }
                public void ProcessPayment(decimal amount) { }
            }
            """;

        var report = _sut.Score(_challenge, code);
        var srp001 = report.RuleResults.Single(r => r.Rule.RuleId == "SRP-001");

        Assert.True(srp001.Passed);
    }

    [Fact]
    public void Score_SRP001_FailsWhenMultiplePublicMethods()
    {
        const string code = """
            public class PaymentProcessor
            {
                public void ProcessPayment(decimal amount) { }
                public void Refund(decimal amount) { }
                public string GetStatus() => "ok";
            }
            """;

        var report = _sut.Score(_challenge, code);
        var srp001 = report.RuleResults.Single(r => r.Rule.RuleId == "SRP-001");

        Assert.False(srp001.Passed);
    }

    // ── Report structure ──────────────────────────────────────────────────────

    [Fact]
    public void Score_ReportContainsAllRules()
    {
        var report = _sut.Score(_challenge, _challenge.InitialCode);

        Assert.Equal(_challenge.ScoringRules.Count, report.RuleResults.Count);
    }

    [Fact]
    public void Score_MaxScoreIsPositiveRulesSum()
    {
        var report = _sut.Score(_challenge, _challenge.InitialCode);
        var expected = _challenge.ScoringRules.Where(r => r.PointValue > 0).Sum(r => r.PointValue);

        Assert.Equal(expected, report.MaxScore);
    }
}
