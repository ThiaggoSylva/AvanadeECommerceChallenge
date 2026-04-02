using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuthService.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.Security;

namespace AuthService.Services;

public sealed class TokenService
{
    private readonly JwtSettings _jwtSettings;

    private static readonly List<AppUser> Users =
    [
        new AppUser { UserName = "admin", Password = "admin123", Role = "Admin" },
        new AppUser { UserName = "seller", Password = "seller123", Role = "Seller" }
    ];

    public TokenService(IOptions<JwtSettings> options)
    {
        _jwtSettings = options.Value;
    }

    public LoginResponse? Authenticate(string userName, string password)
    {
        var user = Users.FirstOrDefault(x =>
            x.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase) &&
            x.Password == password);

        if (user is null)
            return null;

        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Role, user.Role),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new LoginResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
            UserName = user.UserName,
            Role = user.Role
        };
    }
}
