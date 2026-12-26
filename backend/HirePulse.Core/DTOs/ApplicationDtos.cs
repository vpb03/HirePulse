using HirePulse.Core.Enums;

namespace HirePulse.Core.DTOs;

public record CreateApplicationRequest(
	int JobPostingId,
	string ResumeUrl,
	string? Notes
);

public record UpdateApplicationStatusRequest(
	ApplicationStatus Status,
	string? Notes
);

public record ApplicationResponse(
	int Id,
	int JobPostingId,
	string JobTitle,
	string Department,
	int CandidateId,
	string CandidateName,
	string CandidateEmail,
	string ResumeUrl,
	ApplicationStatus Status,
	double? AiMatchScore,
	string? AiSummary,
	string? Notes,
	DateTime CreatedAtUtc
);