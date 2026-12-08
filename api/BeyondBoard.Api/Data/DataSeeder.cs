using BeyondBoard.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace BeyondBoard.Api.Data;

// Lägger in startdata när appen startar.
// Användarna (namn, e-post, lösenord) läses från inställningen "Seed:Users",
// som ligger i user-secrets lokalt – aldrig i repot.
public static class DataSeeder
{
    public static async Task SeedUsersAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        var seedUsers = config.GetSection("Seed:Users").Get<List<SeedUser>>() ?? [];

        foreach (var seed in seedUsers)
        {
            // Finns användaren redan? Då gör vi ingenting.
            if (await userManager.FindByEmailAsync(seed.Email) is not null) continue;

            var user = new AppUser
            {
                UserName = seed.Email,
                Email = seed.Email,
                EmailConfirmed = true,
                Name = seed.Name,
                AvatarColor = seed.AvatarColor
            };

            // UserManager hashar lösenordet – det sparas aldrig i klartext
            var result = await userManager.CreateAsync(user, seed.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Kunde inte skapa {seed.Email}: {errors}");
            }
        }
    }

    // Formen på varje användare i inställningen "Seed:Users"
    private class SeedUser
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string AvatarColor { get; set; } = "purple";
    }
}