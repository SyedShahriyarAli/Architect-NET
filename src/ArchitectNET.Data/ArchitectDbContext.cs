using ArchitectNET.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArchitectNET.Data;

public class ArchitectDbContext(DbContextOptions<ArchitectDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<SubmissionEntity> Submissions => Set<SubmissionEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserEntity>(u =>
        {
            u.HasKey(x => x.Id);
            u.Property(x => x.Username).HasMaxLength(64).IsRequired();
            u.Property(x => x.Email).HasMaxLength(256).IsRequired();
            u.Property(x => x.PasswordHash).IsRequired();
            u.HasIndex(x => x.Username).IsUnique();
            u.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<SubmissionEntity>(s =>
        {
            s.HasKey(x => x.Id);
            s.Property(x => x.ChallengeId).HasMaxLength(128).IsRequired();
            s.HasOne(x => x.User)
             .WithMany(u => u.Submissions)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            s.HasIndex(x => new { x.UserId, x.ChallengeId });
        });
    }
}
