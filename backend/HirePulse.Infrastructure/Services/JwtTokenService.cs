using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HirePulse.Core.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HirePulse.Infrastructure.Services;

public class JwtTokenService(IConfiguration configuration)
{
	public (string Token, DateTime ExpiresAtUtc) GenerateToken(User user)
	{
		var jwtSection = configuration.GetSection("Jwt");
		var key = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");
		var issuer = jwtSection["Issuer"] ?? "HirePulse.API";
		var audience = jwtSection["Audience"] ?? "HirePulse.Client";
		var expiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var mins) ? mins : 60;

		var expiresAtUtc = DateTime.UtcNow.AddMinutes(expiryMinutes);
		var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
		var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

		var claims = new List<Claim>
		{
			new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
			new(JwtRegisteredClaimNames.Email, user.Email),
			new(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new(ClaimTypes.Name, user.FullName),
			new(ClaimTypes.Role, user.Role.ToString())
		};

		var token = new JwtSecurityToken(
			issuer: issuer,
			audience: audience,
			claims: claims,
			expires: expiresAtUtc,
			signingCredentials: credentials
		);

		return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
	}
}