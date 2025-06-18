using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class JWTService : IJWTService
{
    private readonly IConfiguration _configuration;

    private readonly IHttpContextAccessor _httpContextAccessor;

    public JWTService(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
    }
    public string GenerateJwtToken(string email, string role, int? expiryMinutes = null)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");

        // Use the provided expiry time or fallback to the value from appsettings.json
        int tokenExpiryMinutes = expiryMinutes ?? int.Parse(jwtSettings["TokenExpiryMinutes"] ?? "1440");

        var claims = new[]
        {
        new Claim(JwtRegisteredClaimNames.Email, email),
        new Claim(ClaimTypes.Email, email),
        new Claim(ClaimTypes.Role, role),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(tokenExpiryMinutes), // Use UTC time for consistency
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // Validates the JWT Token Passed and extracts Claims.
    public (string, string) ValidateToken(string token)
    {
        try
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");

            var jwtkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]));

            var tokenHandler = new JwtSecurityTokenHandler();
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = jwtkey,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"]
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            var expiryClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp)?.Value;
            if (expiryClaim != null && DateTimeOffset.FromUnixTimeSeconds(long.Parse(expiryClaim)) < DateTime.UtcNow)
            {
                throw new SecurityTokenExpiredException("Token has expired.");
            }

            var emailClaim = jwtToken.Claims.FirstOrDefault(e => e.Type == ClaimTypes.Email)?.Value;
            var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            return (emailClaim, roleClaim);
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while validating the token.");
        }
    }

    public TokenDataDTO GetTokenData()
    {
        var token = _httpContextAccessor.HttpContext.Request.Cookies["AuthToken"];

        if (token == null)
        {
            return new TokenDataDTO()
            {
                IsTokenPresent = false,
            };
        }

        (string email, string role) = ValidateToken(token!);

        TokenDataDTO tokenData = new()
        {
            Email = email,
            Role = role
        };

        return tokenData;
    }

}
