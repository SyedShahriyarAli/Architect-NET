using System.Security.Claims;
using ArchitectNET.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace ArchitectNET.Web.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this WebApplication app)
    {
        app.MapPost("/account/register", (Delegate)RegisterAsync).DisableAntiforgery();
        app.MapPost("/account/login", (Delegate)LoginAsync).DisableAntiforgery();
        app.MapPost("/account/logout", (Delegate)LogoutAsync).DisableAntiforgery();
    }

    private static async Task<IResult> RegisterAsync(
        [FromForm] string username,
        [FromForm] string email,
        [FromForm] string password,
        IAuthService auth,
        HttpContext http)
    {
        var result = await auth.RegisterAsync(username, email, password);

        if (!result.Success)
            return Results.Redirect($"/register?error={Uri.EscapeDataString(result.Error ?? "Registration failed.")}");

        await SignInAsync(http, result.UserId, username);
        return Results.Redirect("/");
    }

    private static async Task<IResult> LoginAsync(
        [FromForm] string username,
        [FromForm] string password,
        [FromForm] string? returnUrl,
        IAuthService auth,
        HttpContext http)
    {
        var result = await auth.LoginAsync(username, password);

        if (!result.Success)
            return Results.Redirect($"/login?error={Uri.EscapeDataString(result.Error ?? "Login failed.")}");

        await SignInAsync(http, result.UserId, result.Username);

        var redirect = string.IsNullOrWhiteSpace(returnUrl) || !returnUrl.StartsWith('/')
            ? "/"
            : returnUrl;
        return Results.Redirect(redirect);
    }

    private static async Task<IResult> LogoutAsync(HttpContext http)
    {
        await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Results.Redirect("/");
    }

    private static Task SignInAsync(HttpContext http, int userId, string username)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, username),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        return http.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
    }
}
