using ArchitectNET.Data.Entities;

namespace ArchitectNET.Data.Repositories;

public interface IUserRepository
{
    Task<UserEntity?> FindByUsernameAsync(string username, CancellationToken ct = default);
    Task<UserEntity?> FindByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(string username, string email, CancellationToken ct = default);
    Task<UserEntity> CreateAsync(UserEntity user, CancellationToken ct = default);
}
