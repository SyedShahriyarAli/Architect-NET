using ArchitectNET.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArchitectNET.Data.Repositories;

public class UserRepository(ArchitectDbContext db) : IUserRepository
{
    public Task<UserEntity?> FindByUsernameAsync(string username, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);

    public Task<UserEntity?> FindByIdAsync(int id, CancellationToken ct = default) =>
        db.Users.FindAsync([id], ct).AsTask();

    public Task<bool> ExistsAsync(string username, string email, CancellationToken ct = default) =>
        db.Users.AnyAsync(u => u.Username == username || u.Email == email, ct);

    public async Task<UserEntity> CreateAsync(UserEntity user, CancellationToken ct = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return user;
    }
}
