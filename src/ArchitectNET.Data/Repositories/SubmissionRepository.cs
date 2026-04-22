using ArchitectNET.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArchitectNET.Data.Repositories;

public class SubmissionRepository(ArchitectDbContext db) : ISubmissionRepository
{
    public async Task SaveAsync(SubmissionEntity submission, CancellationToken ct = default)
    {
        db.Submissions.Add(submission);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<SubmissionEntity>> GetByUserAsync(int userId, CancellationToken ct = default) =>
        await db.Submissions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LeaderboardEntry>> GetLeaderboardAsync(
        string challengeId, int top = 10, CancellationToken ct = default)
    {
        // Best score per user for the given challenge
        var entries = await db.Submissions
            .Where(s => s.ChallengeId == challengeId)
            .GroupBy(s => s.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                BestScore = g.Max(s => s.TotalScore),
                MaxScore = g.Max(s => s.MaxScore),
                AchievedAt = g.OrderByDescending(s => s.TotalScore)
                              .ThenBy(s => s.SubmittedAt)
                              .Select(s => s.SubmittedAt)
                              .First()
            })
            .OrderByDescending(e => e.BestScore)
            .Take(top)
            .Join(db.Users,
                  e => e.UserId,
                  u => u.Id,
                  (e, u) => new LeaderboardEntry(u.Username, e.BestScore, e.MaxScore, e.AchievedAt))
            .ToListAsync(ct);

        return entries;
    }
}
