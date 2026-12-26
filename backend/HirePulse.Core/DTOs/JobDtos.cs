using System.ComponentModel.DataAnnotations;

namespace HirePulse.Core.DTOs;

public record CreateJobRequest(
	[Required, MaxLength(150)] string Title,
	[Required, MaxLength(100)] string Department,
	[Required, MaxLength(100)] string Location,
	[Required] string Description,
	List<string>? RequiredSkills,
	bool IsPublished,
	int? HiringManagerId
);

public record UpdateJobRequest(
	[Required, MaxLength(150)] string Title,
	[Required, MaxLength(100)] string Department,
	[Required, MaxLength(100)] string Location,
	[Required] string Description,
	List<string>? RequiredSkills,
	bool IsPublished,
	int? HiringManagerId
);

public record JobResponse(
	int Id,
	string Title,
	string Department,
	string Location,
	string Description,
	List<string> RequiredSkills,
	bool IsPublished,
	int RecruiterId,
	string RecruiterName,
	int HiringManagerId,
	string HiringManagerName,
	int ApplicationCount,
	DateTime CreatedAtUtc
);