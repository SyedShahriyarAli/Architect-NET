using ArchitectNET.Analyzer.Models;

namespace ArchitectNET.Web.Services;

public interface IChallengeService
{
    IReadOnlyList<Challenge> GetAllChallenges();
    Challenge? GetChallenge(string id);
    ScoreReport Score(string challengeId, string submittedCode);
    Task SaveSubmissionAsync(string challengeId, int userId, ScoreReport report, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetCompletedChallengeIdsAsync(int userId, CancellationToken ct = default);
}
