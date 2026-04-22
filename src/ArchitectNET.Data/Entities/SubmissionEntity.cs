namespace ArchitectNET.Data.Entities;

public class SubmissionEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ChallengeId { get; set; } = string.Empty;
    public int TotalScore { get; set; }
    public int MaxScore { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public UserEntity User { get; set; } = null!;
}
