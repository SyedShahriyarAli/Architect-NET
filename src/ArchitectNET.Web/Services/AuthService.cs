using ArchitectNET.Data.Entities;
using ArchitectNET.Data.Repositories;

namespace ArchitectNET.Web.Services;

public class AuthService(IUserRepository users) : IAuthService
{
    public async Task<RegisterResult> RegisterAsync(
        string username, string email, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
            return new RegisterResult(false, "Username must be at least 3 characters.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return new RegisterResult(false, "A valid email address is required.");

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return new RegisterResult(false, "Password must be at least 8 characters.");

        if (await users.ExistsAsync(username, email, ct))
            return new RegisterResult(false, "Username or email is already taken.");

        var hash = BCrypt.Net.BCrypt.HashPassword(password);
        var user = await users.CreateAsync(new UserEntity
        {
            Username = username.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = hash
        }, ct);

        return new RegisterResult(true, UserId: user.Id);
    }

    public async Task<LoginResult> LoginAsync(
        string username, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return new LoginResult(false, "Username and password are required.");

        var user = await users.FindByUsernameAsync(username.Trim(), ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return new LoginResult(false, "Invalid username or password.");

        return new LoginResult(true, UserId: user.Id, Username: user.Username);
    }
}
