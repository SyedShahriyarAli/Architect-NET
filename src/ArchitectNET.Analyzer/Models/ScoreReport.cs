using ArchitectNET.Analyzer.Models;

namespace ArchitectNET.Analyzer.Models;

public class ScoreReport
{
    public string ChallengeId { get; init; } = string.Empty;
    public int TotalScore { get; init; }
    public int MaxScore { get; init; }
    public List<RuleResult> RuleResults { get; init; } = [];
}

public class RuleResult
{
    public AnalyzerRule Rule { get; init; } = null!;
    public bool Passed { get; init; }
    public int PointsAwarded { get; init; }
}
