using HirePulse.Core.Enums;

namespace HirePulse.Core.Entities;

public class User : BaseEntity
{
	public string FullName { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string PasswordHash { get; set; } = string.Empty;
	public UserRole Role { get; set; } = UserRole.Candidate;
	public bool IsActive { get; set; } = true;

	public ICollection<Application> Applications { get; set; } = new List<Application>();
	public ICollection<JobPosting> RecruitedJobs { get; set; } = new List<JobPosting>();
	public ICollection<JobPosting> ManagedJobs { get; set; } = new List<JobPosting>();
}