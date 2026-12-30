using System.Security.Claims;
using System.Text.Json;
using HirePulse.Core.DTOs;
using HirePulse.Core.Entities;
using HirePulse.Core.Enums;
using HirePulse.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HirePulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
	private readonly AppDbContext _db;

	public JobsController(AppDbContext db)
	{
		_db = db;
	}

	// GET: api/jobs?search=...&department=...&location=...
	[HttpGet]
	[AllowAnonymous]
	public async Task<ActionResult<List<JobResponse>>> GetAll(
		[FromQuery] string? search,
		[FromQuery] string? department,
		[FromQuery] string? location)
	{
		var query = _db.JobPostings
			.AsNoTracking()
			.Include(j => j.Recruiter)
			.Include(j => j.HiringManager)
			.Include(j => j.Applications)
			.AsQueryable();

		var currentUserId = GetCurrentUserId();
		var isAdmin = User.Identity?.IsAuthenticated == true && User.IsInRole(UserRole.Admin.ToString());

		if (!isAdmin)
		{
			if (IsStaffUser() && currentUserId.HasValue)
			{
				query = query.Where(j =>
					j.IsPublished ||
					j.RecruiterId == currentUserId.Value ||
					j.HiringManagerId == currentUserId.Value);
			}
			else
			{
				query = query.Where(j => j.IsPublished);
			}
		}

		if (!string.IsNullOrWhiteSpace(search))
		{
			var term = search.Trim().ToLower();
			query = query.Where(j =>
				j.Title.ToLower().Contains(term) ||
				j.Description.ToLower().Contains(term));
		}

		if (!string.IsNullOrWhiteSpace(department))
		{
			query = query.Where(j => j.Department.ToLower() == department.Trim().ToLower());
		}

		if (!string.IsNullOrWhiteSpace(location))
		{
			query = query.Where(j => j.Location.ToLower() == location.Trim().ToLower());
		}

		var jobs = await query
			.OrderByDescending(j => j.Id)
			.ToListAsync();

		return Ok(jobs.Select(MapToResponse).ToList());
	}

	// GET: api/jobs/{id}
	[HttpGet("{id:int}")]
	[AllowAnonymous]
	public async Task<ActionResult<JobResponse>> GetById(int id)
	{
		var job = await _db.JobPostings
			.AsNoTracking()
			.Include(j => j.Recruiter)
			.Include(j => j.HiringManager)
			.Include(j => j.Applications)
			.FirstOrDefaultAsync(j => j.Id == id);

		if (job is null)
			return NotFound(new { message = "Job posting not found." });

		if (!job.IsPublished)
		{
			var currentUserId = GetCurrentUserId();
			if (!currentUserId.HasValue || !CanManageJob(job, currentUserId.Value))
				return NotFound(new { message = "Job posting not found." });
		}

		return Ok(MapToResponse(job));
	}

	// POST: api/jobs
	[HttpPost]
	[Authorize(Roles = "Recruiter,HiringManager,Admin")]
	public async Task<ActionResult<JobResponse>> Create([FromBody] CreateJobRequest request)
	{
		var currentUserId = GetCurrentUserId();
		if (currentUserId is null)
			return Unauthorized();

		// Default HiringManagerId to current user if omitted
		var hiringManagerId = request.HiringManagerId ?? currentUserId.Value;

		var hiringManagerExists = await _db.Users.AnyAsync(u => u.Id == hiringManagerId);
		if (!hiringManagerExists)
			return BadRequest(new { message = $"Hiring manager with ID {hiringManagerId} not found." });

		var job = new JobPosting
		{
			Title = request.Title.Trim(),
			Department = request.Department.Trim(),
			Location = request.Location.Trim(),
			Description = request.Description.Trim(),
			RequiredSkillsJson = JsonSerializer.Serialize(request.RequiredSkills ?? new List<string>()),
			IsPublished = request.IsPublished,
			RecruiterId = currentUserId.Value,
			HiringManagerId = hiringManagerId
		};

		_db.JobPostings.Add(job);
		await _db.SaveChangesAsync();

		await _db.Entry(job).Reference(j => j.Recruiter).LoadAsync();
		await _db.Entry(job).Reference(j => j.HiringManager).LoadAsync();

		return CreatedAtAction(nameof(GetById), new { id = job.Id }, MapToResponse(job));
	}

	// PUT: api/jobs/{id}
	[HttpPut("{id:int}")]
	[Authorize(Roles = "Recruiter,HiringManager,Admin")]
	public async Task<ActionResult<JobResponse>> Update(int id, [FromBody] UpdateJobRequest request)
	{
		var currentUserId = GetCurrentUserId();
		if (currentUserId is null)
			return Unauthorized();

		var job = await _db.JobPostings
			.Include(j => j.Recruiter)
			.Include(j => j.HiringManager)
			.Include(j => j.Applications)
			.FirstOrDefaultAsync(j => j.Id == id);

		if (job is null)
			return NotFound(new { message = "Job posting not found." });

		if (!CanManageJob(job, currentUserId.Value))
			return Forbid();

		if (request.HiringManagerId.HasValue && request.HiringManagerId.Value != job.HiringManagerId)
		{
			var hmExists = await _db.Users.AnyAsync(u => u.Id == request.HiringManagerId.Value);
			if (!hmExists)
				return BadRequest(new { message = $"Hiring manager with ID {request.HiringManagerId.Value} not found." });

			job.HiringManagerId = request.HiringManagerId.Value;
		}

		job.Title = request.Title.Trim();
		job.Department = request.Department.Trim();
		job.Location = request.Location.Trim();
		job.Description = request.Description.Trim();
		job.RequiredSkillsJson = JsonSerializer.Serialize(request.RequiredSkills ?? new List<string>());
		job.IsPublished = request.IsPublished;

		await _db.SaveChangesAsync();
		await _db.Entry(job).Reference(j => j.HiringManager).LoadAsync();

		return Ok(MapToResponse(job));
	}

	// DELETE: api/jobs/{id}
	[HttpDelete("{id:int}")]
	[Authorize(Roles = "Recruiter,HiringManager,Admin")]
	public async Task<IActionResult> Delete(int id)
	{
		var currentUserId = GetCurrentUserId();
		if (currentUserId is null)
			return Unauthorized();

		var job = await _db.JobPostings.FirstOrDefaultAsync(j => j.Id == id);
		if (job is null)
			return NotFound(new { message = "Job posting not found." });

		if (!CanManageJob(job, currentUserId.Value))
			return Forbid();

		_db.JobPostings.Remove(job);
		await _db.SaveChangesAsync();

		return NoContent();
	}

	private int? GetCurrentUserId()
	{
		var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
		return int.TryParse(value, out var id) ? id : null;
	}

	private bool IsStaffUser()
	{
		if (User.Identity?.IsAuthenticated != true)
			return false;

		return User.IsInRole(UserRole.Recruiter.ToString())
			|| User.IsInRole(UserRole.HiringManager.ToString())
			|| User.IsInRole(UserRole.Admin.ToString());
	}

	private bool CanManageJob(JobPosting job, int currentUserId)
	{
		if (User.IsInRole(UserRole.Admin.ToString()))
			return true;

		return job.RecruiterId == currentUserId || job.HiringManagerId == currentUserId;
	}

	private static JobResponse MapToResponse(JobPosting job)
	{
		var skills = string.IsNullOrWhiteSpace(job.RequiredSkillsJson)
			? new List<string>()
			: JsonSerializer.Deserialize<List<string>>(job.RequiredSkillsJson) ?? new List<string>();

		return new JobResponse(
			Id: job.Id,
			Title: job.Title,
			Department: job.Department,
			Location: job.Location,
			Description: job.Description,
			RequiredSkills: skills,
			IsPublished: job.IsPublished,
			RecruiterId: job.RecruiterId,
			RecruiterName: job.Recruiter?.FullName ?? string.Empty,
			HiringManagerId: job.HiringManagerId,
			HiringManagerName: job.HiringManager?.FullName ?? string.Empty,
			ApplicationCount: job.Applications?.Count ?? 0,
			CreatedAtUtc: job.CreatedAtUtc
		);
	}
}