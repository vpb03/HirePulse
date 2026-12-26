using HirePulse.Core.Enums;

namespace HirePulse.Core.DTOs;

public record RegisterRequest(
	string FullName,
	string Email,
	string Password,
	UserRole Role = UserRole.Candidate
);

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