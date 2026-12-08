using System.Security.Claims;
using BeyondBoard.Api.Models;
using BeyondBoard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BeyondBoard.Api.Controllers;

// Inloggning, utloggning och "vem är jag".
// Alla adresser börjar med /api/auth
[ApiController]
[Route("api/auth")]
public class AuthController(UserManager<AppUser> userManager, TokenService tokenService, IConfiguration config)
    : ControllerBase
{
    // Namnet på cookien som bär token
    public const string CookieName = "bb_auth";

    // POST /api/auth/login – logga in med e-post och lösenord
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        // Samma svar oavsett om e-post eller lösenord är fel,
        // så att ingen kan ta reda på vilka konton som finns
        if (user is null) return Unauthorized();

        // Skydd mot gissning: kontot låses efter flera felaktiga försök
        if (await userManager.IsLockedOutAsync(user)) return Unauthorized();

        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            await userManager.AccessFailedAsync(user);
            return Unauthorized();
        }

        await userManager.ResetAccessFailedCountAsync(user);

        // Skapa token och lägg den i en httpOnly-cookie
        var token = tokenService.CreateToken(user);
        Response.Cookies.Append(CookieName, token, new CookieOptions
        {
            HttpOnly = true,                 // JavaScript kan inte läsa cookien (skydd mot XSS)
            Secure = true,                   // skickas bara över HTTPS (localhost räknas som säkert)
            SameSite = SameSiteMode.Lax,     // skickas inte med anrop från andra webbplatser
            Expires = DateTimeOffset.UtcNow.AddHours(config.GetValue<int>("Jwt:ExpiresHours"))
        });

        return ToDto(user);
    }

    // POST /api/auth/logout – logga ut genom att ta bort cookien
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(CookieName);
        return NoContent();
    }

    // GET /api/auth/me – vem är inloggad? Kräver giltig token.
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me()
    {
        // Användarens id står i token (claimet "sub")
        var userId = User.FindFirstValue("sub");
        var user = userId is null ? null : await userManager.FindByIdAsync(userId);
        if (user is null) return Unauthorized();

        return ToDto(user);
    }

    private static UserDto ToDto(AppUser user) =>
        new(user.Id, user.Name, user.Email ?? "", user.AvatarColor);
}

// Det frontend skickar vid inloggning
public record LoginRequest(string Email, string Password);

// Det API:et skickar tillbaka om användaren – aldrig lösenord eller hash
public record UserDto(int Id, string Name, string Email, string AvatarColor);