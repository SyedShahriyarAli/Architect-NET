namespace ArchitectNET.Web.Services;

public record RegisterResult(bool Success, string? Error = null, int UserId = 0);
public record LoginResult(bool Success, string? Error = null, int UserId = 0, string Username = "");

public interface IAuthService
{
    Task<RegisterResult> RegisterAsync(string username, string email, string password, CancellationToken ct = default);
    Task<LoginResult> LoginAsync(string username, string password, CancellationToken ct = default);
}
