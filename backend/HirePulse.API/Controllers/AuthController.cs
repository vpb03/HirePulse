using System.Security.Claims;
using HirePulse.Core.DTOs;
using HirePulse.Core.Entities;
using HirePulse.Infrastructure.Data;
using HirePulse.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HirePulse.Core.Enums;

namespace HirePulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, JwtTokenService jwtTokenService) : ControllerBase
{
	[HttpPost("register")]
	public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
	{
		var email = request.Email.Trim().ToLowerInvariant();

		var exists = await db.Users.AnyAsync(u => u.Email == email);
		if (exists)
			return Conflict(new { message = "An account with this email already exists." });

		var user = new User
		{
			FullName = request.FullName.Trim(),
			Email = email,
			PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
			Role = UserRole.Candidate,
			IsActive = true
		};

		db.Users.Add(user);
		await db.SaveChangesAsync();

		var (token, expiresAtUtc) = jwtTokenService.GenerateToken(user);
		return Ok(new AuthResponse(user.Id, user.FullName, user.Email, user.Role, token, expiresAtUtc));
	}

	[HttpPost("login")]
	public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
	{
		var email = request.Email.Trim().ToLowerInvariant();

		var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
		if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
			return Unauthorized(new { message = "Invalid email or password." });

		var (token, expiresAtUtc) = jwtTokenService.GenerateToken(user);
		return Ok(new AuthResponse(user.Id, user.FullName, user.Email, user.Role, token, expiresAtUtc));
	}

	[Authorize]
	[HttpGet("me")]
	public ActionResult<object> Me()
	{
		return Ok(new
		{
			UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
			FullName = User.FindFirstValue(ClaimTypes.Name),
			Email = User.FindFirstValue(ClaimTypes.Email),
			Role = User.FindFirstValue(ClaimTypes.Role)
		});
	}
}