namespace ArchitectNET.Analyzer.Models;

public class CouplingScoreResult
{
    public int Score { get; init; }
    public int DirectInstantiations { get; init; }
    public int InterfaceInjections { get; init; }
    public List<string> Violations { get; init; } = [];
    public List<string> Rewards { get; init; } = [];
}
