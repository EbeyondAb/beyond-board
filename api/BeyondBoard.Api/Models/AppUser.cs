using Microsoft.AspNetCore.Identity;

namespace BeyondBoard.Api.Models;

// En person i teamet. Ärver från IdentityUser, som redan har
// e-post, hashat lösenord och allt annat inloggningen behöver.
public class AppUser : IdentityUser<int>
{
    // Visas i kortdetaljen, t.ex. "Emma Golander"
    public string Name { get; set; } = string.Empty;

    // Färgnyckel ur paletten för initialerna, t.ex. "purple" eller "mint"
    public string AvatarColor { get; set; } = "purple";
}