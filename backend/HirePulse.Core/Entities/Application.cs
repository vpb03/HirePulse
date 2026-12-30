using HirePulse.Core.Enums;

namespace HirePulse.Core.Entities;

public class Application : BaseEntity
{
	public int JobPostingId { get; set; }
	public JobPosting? JobPosting { get; set; }

	public int CandidateId { get; set; }
	public User? Candidate { get; set; }

	public string ResumeUrl { get; set; } = string.Empty;
	public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
	public double? AiMatchScore { get; set; }
	public string? AiSummary { get; set; }
	public string? Notes { get; set; }
	public string? CoverNote { get; set; }
}