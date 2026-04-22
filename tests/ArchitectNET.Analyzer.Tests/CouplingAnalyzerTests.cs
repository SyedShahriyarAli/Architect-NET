using ArchitectNET.Analyzer.Analyzers;

namespace ArchitectNET.Analyzer.Tests;

public class CouplingAnalyzerTests
{
    private readonly CouplingAnalyzer _sut = new();

    // ── Direct Instantiation Detection ──────────────────────────────────────

    [Fact]
    public void Analyze_SpaghettiCode_DetectsDirectInstantiations()
    {
        const string code = """
            public class OrderService
            {
                public void PlaceOrder()
                {
                    var repo = new SqlOrderRepository();
                    repo.Save(new Order());
                }
            }
            """;

        var result = _sut.Analyze(code);

        Assert.Equal(2, result.DirectInstantiations);
        Assert.Contains(result.Violations, v => v.Contains("SqlOrderRepository"));
        Assert.Contains(result.Violations, v => v.Contains("Order"));
    }

    [Fact]
    public void Analyze_SpaghettiCode_AppliesPenaltyToScore()
    {
        const string code = """
            public class Foo
            {
                public void Bar() { var x = new MyService(); }
            }
            """;

        var result = _sut.Analyze(code);

        Assert.Equal(-10, result.Score); // 1 instantiation × -10
    }

    [Fact]
    public void Analyze_FrameworkTypes_AreNotFlaggedAsViolations()
    {
        const string code = """
            public class Foo
            {
                public void Bar()
                {
                    var list = new List<string>();
                    var dict = new Dictionary<string, int>();
                    var sb = new StringBuilder();
                }
            }
            """;

        var result = _sut.Analyze(code);

        Assert.Equal(0, result.DirectInstantiations);
        Assert.Empty(result.Violations);
    }

    // ── Interface Injection Detection ────────────────────────────────────────

    [Fact]
    public void Analyze_InterfaceInjection_DetectsAndRewards()
    {
        const string code = """
            public class PaymentProcessor
            {
                private readonly IPaymentGateway _gateway;
                private readonly ILogger _logger;

                public PaymentProcessor(IPaymentGateway gateway, ILogger logger)
                {
                    _gateway = gateway;
                    _logger = logger;
                }
            }
            """;

        var result = _sut.Analyze(code);

        Assert.Equal(2, result.InterfaceInjections);
        Assert.Contains(result.Rewards, r => r.Contains("IPaymentGateway"));
        Assert.Contains(result.Rewards, r => r.Contains("ILogger"));
    }

    [Fact]
    public void Analyze_InterfaceInjection_AddsRewardToScore()
    {
        const string code = """
            public class Foo
            {
                public Foo(IBarService bar) { }
            }
            """;

        var result = _sut.Analyze(code);

        Assert.Equal(15, result.Score); // 1 injection × +15
    }

    [Fact]
    public void Analyze_ConcreteConstructorParam_IsNotRewarded()
    {
        const string code = """
            public class Foo
            {
                public Foo(BarService bar) { }
            }
            """;

        var result = _sut.Analyze(code);

        Assert.Equal(0, result.InterfaceInjections);
        Assert.Equal(0, result.Score);
    }

    // ── Mixed Code Scoring ───────────────────────────────────────────────────

    [Fact]
    public void Analyze_MixedCode_CombinesPenaltiesAndRewards()
    {
        const string code = """
            public class PaymentProcessor
            {
                public PaymentProcessor(IPaymentGateway gateway) { }

                public void Process()
                {
                    var logger = new FileLogger();
                }
            }
            """;

        var result = _sut.Analyze(code);

        // +15 (1 injection) - 10 (1 instantiation) = 5
        Assert.Equal(5, result.Score);
        Assert.Equal(1, result.InterfaceInjections);
        Assert.Equal(1, result.DirectInstantiations);
    }

    [Fact]
    public void Analyze_CleanCode_ScoresPositive()
    {
        const string code = """
            public class PaymentProcessor
            {
                private readonly IPaymentGateway _gateway;
                private readonly ILogger _logger;
                private readonly IPaymentRepository _repo;

                public PaymentProcessor(
                    IPaymentGateway gateway,
                    ILogger logger,
                    IPaymentRepository repo)
                {
                    _gateway = gateway;
                    _logger = logger;
                    _repo = repo;
                }

                public void Process(decimal amount)
                {
                    _gateway.Charge(amount);
                    _logger.Log($"Charged {amount}");
                    _repo.Save(amount);
                }
            }
            """;

        var result = _sut.Analyze(code);

        Assert.Equal(45, result.Score); // 3 injections × +15
        Assert.Equal(0, result.DirectInstantiations);
    }

    // ── Helper Method Unit Tests ─────────────────────────────────────────────

    [Theory]
    [InlineData("IPaymentGateway", true)]
    [InlineData("ILogger", true)]
    [InlineData("IRepository", true)]
    [InlineData("Implementor", false)]
    [InlineData("PaymentService", false)]
    [InlineData("string", false)]
    [InlineData("I", false)]          // too short
    [InlineData("Interesting", false)] // I followed by lowercase
    public void IsInterfaceType_ReturnsExpectedResult(string typeName, bool expected)
    {
        Assert.Equal(expected, CouplingAnalyzer.IsInterfaceType(typeName));
    }

    [Theory]
    [InlineData("List", true)]
    [InlineData("List<string>", true)]
    [InlineData("Dictionary<string, int>", true)]
    [InlineData("StringBuilder", true)]
    [InlineData("MyService", false)]
    [InlineData("SqlRepository", false)]
    public void IsFrameworkType_ReturnsExpectedResult(string typeName, bool expected)
    {
        Assert.Equal(expected, CouplingAnalyzer.IsFrameworkType(typeName));
    }
}
