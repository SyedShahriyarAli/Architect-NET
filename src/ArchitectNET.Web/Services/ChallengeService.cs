using ArchitectNET.Analyzer.Analyzers;
using ArchitectNET.Analyzer.Challenges;
using ArchitectNET.Analyzer.Models;
using ArchitectNET.Data.Entities;
using ArchitectNET.Data.Repositories;

namespace ArchitectNET.Web.Services;

public class ChallengeService(ISubmissionRepository submissions) : IChallengeService
{
    // Challenges are auto-discovered from the Analyzer assembly via ChallengeRegistry.
    // To add a new challenge, add a ChallengeXX_*.cs file to ArchitectNET.Analyzer/Challenges/
    // with a `public static Challenge Create()` method — no changes needed here.
    private static IReadOnlyDictionary<string, Challenge> Challenges => ChallengeRegistry.All;

    public IReadOnlyList<Challenge> GetAllChallenges() =>
        Challenges.Values.ToList().AsReadOnly();

    public Challenge? GetChallenge(string id) =>
        Challenges.TryGetValue(id, out var c) ? c : null;

    public ScoreReport Score(string challengeId, string submittedCode)
    {
        if (!Challenges.TryGetValue(challengeId, out var challenge))
            throw new KeyNotFoundException($"Challenge '{challengeId}' not found.");

        return new ChallengeScorer().Score(challenge, submittedCode);
    }

    public Task SaveSubmissionAsync(string challengeId, int userId, ScoreReport report, CancellationToken ct = default)
    {
        var entity = new SubmissionEntity
        {
            UserId = userId,
            ChallengeId = challengeId,
            TotalScore = report.TotalScore,
            MaxScore = report.MaxScore,
            SubmittedAt = DateTime.UtcNow
        };
        return submissions.SaveAsync(entity, ct);
    }

    public async Task<IReadOnlyList<string>> GetCompletedChallengeIdsAsync(int userId, CancellationToken ct = default)
    {
        var userSubmissions = await submissions.GetByUserAsync(userId, ct);
        // A challenge is "completed" when the user has scored >= 60% at least once
        return userSubmissions
            .Where(s => s.MaxScore > 0 && (double)s.TotalScore / s.MaxScore >= 0.6)
            .Select(s => s.ChallengeId)
            .Distinct()
            .ToList()
            .AsReadOnly();
    }
}
