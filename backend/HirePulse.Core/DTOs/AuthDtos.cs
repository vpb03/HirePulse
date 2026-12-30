using HirePulse.Core.Enums;

using System.ComponentModel.DataAnnotations;

namespace HirePulse.Core.DTOs;

public record RegisterRequest(
	[Required, MaxLength(100)] string FullName,
	[Required, EmailAddress] string Email,
	[Required, MinLength(12), MaxLength(128)] string Password);


public record LoginRequest(
	string Email,
	string Password
);

 public record AuthResponse(
	int UserId,
	string FullName,
	string Email,
	UserRole Role,
	string Token,
	DateTime ExpiresAtUtc
);