using HirePulse.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HirePulse.Infrastructure.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}

	public DbSet<User> Users => Set<User>();
	public DbSet<JobPosting> JobPostings => Set<JobPosting>();
	public DbSet<Application> Applications => Set<Application>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// User
		modelBuilder.Entity<User>(entity =>
		{
			entity.HasIndex(u => u.Email).IsUnique();
			entity.Property(u => u.FullName).HasMaxLength(150).IsRequired();
			entity.Property(u => u.Email).HasMaxLength(255).IsRequired();
			entity.Property(u => u.PasswordHash).IsRequired();
		});

		// JobPosting (two FKs pointing to User -> use Restrict to avoid SQL Server multiple cascade paths)
		modelBuilder.Entity<JobPosting>(entity =>
		{
			entity.Property(j => j.Title).HasMaxLength(200).IsRequired();
			entity.Property(j => j.Department).HasMaxLength(100).IsRequired();
			entity.Property(j => j.Location).HasMaxLength(150).IsRequired();

			entity.HasOne(j => j.Recruiter)
				  .WithMany(u => u.RecruitedJobs)
				  .HasForeignKey(j => j.RecruiterId)
				  .OnDelete(DeleteBehavior.Restrict);

			entity.HasOne(j => j.HiringManager)
				  .WithMany(u => u.ManagedJobs)
				  .HasForeignKey(j => j.HiringManagerId)
				  .OnDelete(DeleteBehavior.Restrict);
		});

		// Application (prevent duplicate applications from the same candidate to the same job)
		modelBuilder.Entity<Application>(entity =>
		{
			entity.HasIndex(a => new { a.JobPostingId, a.CandidateId }).IsUnique();
			entity.Property(a => a.ResumeUrl).HasMaxLength(500).IsRequired();

			entity.HasOne(a => a.JobPosting)
				  .WithMany(j => j.Applications)
				  .HasForeignKey(a => a.JobPostingId)
				  .OnDelete(DeleteBehavior.Cascade);

			entity.HasOne(a => a.Candidate)
				  .WithMany(u => u.Applications)
				  .HasForeignKey(a => a.CandidateId)
				  .OnDelete(DeleteBehavior.Restrict);
		});
	}
}