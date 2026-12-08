using System.Security.Claims;
using System.Text;
using BeyondBoard.Api.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BeyondBoard.Api.Services;

// Skapar en JWT-token (inloggningsbeviset) för en användare.
// IConfiguration ger tillgång till inställningarna i appsettings.json
// och user-secrets (Jwt:Key, Jwt:Issuer, Jwt:Audience, Jwt:ExpiresHours).
public class TokenService(IConfiguration config)
{
    public string CreateToken(AppUser user)
    {
        // Den hemliga nyckeln som token signeras med
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = config["Jwt:Issuer"],
            Audience = config["Jwt:Audience"],

            // Token slutar gälla efter 8 timmar
            Expires = DateTime.UtcNow.AddHours(config.GetValue<int>("Jwt:ExpiresHours")),

            // Signera med nyckeln, så att ingen kan ändra eller förfalska token
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),

            // "Claims" = uppgifter om användaren som följer med i token
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),  // användarens id
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.Name, user.Name)
            ])
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}