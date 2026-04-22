using ArchitectNET.Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp;

namespace ArchitectNET.Analyzer.Analyzers;

public class ChallengeScorer
{
    public ScoreReport Score(Challenge challenge, string submittedCode)
    {
        var tree = CSharpSyntaxTree.ParseText(submittedCode);
        var root = tree.GetRoot();
        var ruleResults = new List<RuleResult>();

        foreach (var rule in challenge.ScoringRules)
        {
            var passed = rule.Evaluator?.Invoke(root) ?? false;
            ruleResults.Add(new RuleResult
            {
                Rule = rule,
                Passed = passed,
                PointsAwarded = passed ? rule.PointValue : 0
            });
        }

        return new ScoreReport
        {
            ChallengeId = challenge.Id,
            TotalScore = ruleResults.Sum(r => r.PointsAwarded),
            MaxScore = challenge.ScoringRules.Where(r => r.PointValue > 0).Sum(r => r.PointValue),
            RuleResults = ruleResults
        };
    }
}
