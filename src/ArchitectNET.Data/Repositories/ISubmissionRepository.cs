using ArchitectNET.Data.Entities;

namespace ArchitectNET.Data.Repositories;

public interface ISubmissionRepository
{
    Task SaveAsync(SubmissionEntity submission, CancellationToken ct = default);
    Task<IReadOnlyList<SubmissionEntity>> GetByUserAsync(int userId, CancellationToken ct = default);
    Task<IReadOnlyList<LeaderboardEntry>> GetLeaderboardAsync(string challengeId, int top = 10, CancellationToken ct = default);
}

public record LeaderboardEntry(string Username, int BestScore, int MaxScore, DateTime AchievedAt);
