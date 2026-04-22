using Microsoft.CodeAnalysis;

namespace ArchitectNET.Analyzer.Models;

public enum DifficultyLevel { Beginner, Intermediate, Advanced }
public enum ChallengeCategory { SOLID, Creational, Structural, Behavioral }
public enum AnalyzerSeverity { Info, Warning, Error }

public class Challenge
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Briefing { get; init; } = string.Empty;
    public string InitialCode { get; init; } = string.Empty;
    public string Phase2Requirement { get; init; } = string.Empty;
    public string ModelAnswer { get; init; } = string.Empty;
    public List<AnalyzerRule> ScoringRules { get; init; } = [];
    public ChallengeCategory Category { get; init; }
    public DifficultyLevel Difficulty { get; init; }
}

public class AnalyzerRule
{
    public string RuleId { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int PointValue { get; init; }
    public AnalyzerSeverity Severity { get; init; }

    /// <summary>
    /// The rule's evaluation logic. Receives the parsed syntax tree root and
    /// returns true when the rule condition is met (for rewards) or when the
    /// violation is detected (for penalties). Challenge classes set this when
    /// building their <see cref="ScoringRules"/>.
    /// </summary>
    public Func<SyntaxNode, bool>? Evaluator { get; init; }
}
