namespace HirePulse.Core.Entities;

public class JobPosting : BaseEntity
{
	public string Title { get; set; } = string.Empty;
	public string Department { get; set; } = string.Empty;
	public string Location { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public string RequiredSkillsJson { get; set; } = "[]";
	public bool IsPublished { get; set; }

	public int RecruiterId { get; set; }
	public User? Recruiter { get; set; }

	public int HiringManagerId { get; set; }
	public User? HiringManager { get; set; }

	public ICollection<Application> Applications { get; set; } = new List<Application>();
}