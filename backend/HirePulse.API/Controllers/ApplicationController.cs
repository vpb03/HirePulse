using System.Security.Claims;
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
[Authorize]
public class ApplicationsController : ControllerBase
{
	private readonly AppDbContext _db;

	public ApplicationsController(AppDbContext db)
	{
		_db = db;
	}

	// POST: api/applications
	[HttpPost]
	[Authorize(Roles = "Candidate,Admin")]
	public async Task<ActionResult<CandidateApplicationResponse>> Create([FromBody] CreateApplicationRequest request)
	{
		var currentUserId = GetCurrentUserId();
		if (currentUserId is null)
			return Unauthorized();

		if (string.IsNullOrWhiteSpace(request.ResumeUrl))
			return BadRequest(new { message = "ResumeUrl is required." });

		var job = await _db.JobPostings
			.AsNoTracking()
			.FirstOrDefaultAsync(j => j.Id == request.JobPostingId);

		if (job is null || !job.IsPublished)
			return NotFound(new { message = "Published job posting not found." });

		var alreadyApplied = await _db.Applications
			.AnyAsync(a => a.JobPostingId == request.JobPostingId && a.CandidateId == currentUserId.Value);

		if (alreadyApplied)
			return Conflict(new { message = "You have already applied to this job posting." });

		var application = new Application
		{
			JobPostingId = request.JobPostingId,
			CandidateId = currentUserId.Value,
			ResumeUrl = request.ResumeUrl.Trim(),
			CoverNote = string.IsNullOrWhiteSpace(request.CoverNote) ? null : request.CoverNote.Trim(),
			Status = ApplicationStatus.Applied
		};

		_db.Applications.Add(application);
		await _db.SaveChangesAsync();

		await _db.Entry(application).Reference(a => a.JobPosting).LoadAsync();
		await _db.Entry(application).Reference(a => a.Candidate).LoadAsync();

		return CreatedAtAction(nameof(GetById), new { id = application.Id }, MapToCandidateResponse(application));
	}

	// GET: api/applications/my
	[HttpGet("my")]
	public async Task<ActionResult<List<CandidateApplicationResponse>>> GetMine()
	{
		var currentUserId = GetCurrentUserId();
		if (currentUserId is null)
			return Unauthorized();

		var applications = await _db.Applications
			.AsNoTracking()
			.Include(a => a.JobPosting)
			.Include(a => a.Candidate)
			.Where(a => a.CandidateId == currentUserId.Value)
			.OrderByDescending(a => a.Id)
			.ToListAsync();

		return Ok(applications.Select(MapToCandidateResponse).ToList());
	}

	// GET: api/applications/job/{jobPostingId}
	[HttpGet("job/{jobPostingId:int}")]
	[Authorize(Roles = "Recruiter,HiringManager,Admin")]
	public async Task<ActionResult<List<ApplicationResponse>>> GetByJob(int jobPostingId)
	{
		var currentUserId = GetCurrentUserId();
		if (currentUserId is null)
			return Unauthorized();

		var job = await _db.JobPostings
			.AsNoTracking()
			.FirstOrDefaultAsync(j => j.Id == jobPostingId);

		if (job is null)
			return NotFound(new { message = "Job posting not found." });

		if (!CanManageJob(job, currentUserId.Value))
			return Forbid();

		var applications = await _db.Applications
			.AsNoTracking()
			.Include(a => a.JobPosting)
			.Include(a => a.Candidate)
			.Where(a => a.JobPostingId == jobPostingId)
			.OrderByDescending(a => a.Id)
			.ToListAsync();

		return Ok(applications.Select(MapToResponse).ToList());
	}

	// GET: api/applications/{id}
	[HttpGet("{id:int}")]
	public async Task<ActionResult<object>> GetById(int id)
	{
		var currentUserId = GetCurrentUserId();
		if (currentUserId is null)
			return Unauthorized();

		var application = await _db.Applications
			.AsNoTracking()
			.Include(a => a.JobPosting)
			.Include(a => a.Candidate)
			.FirstOrDefaultAsync(a => a.Id == id);

		if (application is null || application.JobPosting is null)
			return NotFound(new { message = "Application not found." });

		var isOwner = application.CandidateId == currentUserId.Value;
		var canManage = CanManageJob(application.JobPosting, currentUserId.Value);

		if (!isOwner && !canManage)
			return Forbid();

		if (canManage)
			return Ok(MapToResponse(application));

		return Ok(MapToCandidateResponse(application));
	}

	// PATCH: api/applications/{id}/status
	[HttpPatch("{id:int}/status")]
	[Authorize(Roles = "Recruiter,HiringManager,Admin")]
	public async Task<ActionResult<ApplicationResponse>> UpdateStatus(
		int id,
		[FromBody] UpdateApplicationStatusRequest request)
	{
		var currentUserId = GetCurrentUserId();
		if (currentUserId is null)
			return Unauthorized();

		var application = await _db.Applications
			.Include(a => a.JobPosting)
			.Include(a => a.Candidate)
			.FirstOrDefaultAsync(a => a.Id == id);

		if (application is null || application.JobPosting is null)
			return NotFound(new { message = "Application not found." });

		if (!CanManageJob(application.JobPosting, currentUserId.Value))
			return Forbid();

		application.Status = request.Status;
		if (request.Notes is not null)
		{
			application.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
		}

		await _db.SaveChangesAsync();

		return Ok(MapToResponse(application));
	}

	// DELETE: api/applications/{id}
	[HttpDelete("{id:int}")]
	public async Task<IActionResult> Delete(int id)
	{
		var currentUserId = GetCurrentUserId();
		if (currentUserId is null)
			return Unauthorized();

		var application = await _db.Applications.FirstOrDefaultAsync(a => a.Id == id);
		if (application is null)
			return NotFound(new { message = "Application not found." });

		var isAdmin = User.IsInRole(UserRole.Admin.ToString());
		var isOwner = application.CandidateId == currentUserId.Value;
		var canWithdraw = isOwner && application.Status == ApplicationStatus.Applied;

		if (isAdmin && !isOwner)
		{
			_db.Applications.Remove(application);
		}
		else if (canWithdraw)
		{
			application.Status = ApplicationStatus.Withdrawn;
		}
		else
		{
			return Forbid();
		}

		await _db.SaveChangesAsync();

		return NoContent();
	}

	private int? GetCurrentUserId()
	{
		var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
		return int.TryParse(value, out var id) ? id : null;
	}

	private bool CanManageJob(JobPosting job, int currentUserId)
	{
		if (User.IsInRole(UserRole.Admin.ToString()))
			return true;

		return job.RecruiterId == currentUserId || job.HiringManagerId == currentUserId;
	}

	private static CandidateApplicationResponse MapToCandidateResponse(Application a) => new(
		Id: a.Id,
		JobPostingId: a.JobPostingId,
		JobTitle: a.JobPosting?.Title ?? string.Empty,
		Department: a.JobPosting?.Department ?? string.Empty,
		ResumeUrl: a.ResumeUrl,
		Status: a.Status,
		CoverNote: a.CoverNote,
		CreatedAtUtc: a.CreatedAtUtc
	);

	private static ApplicationResponse MapToResponse(Application a) => new(
		Id: a.Id,
		JobPostingId: a.JobPostingId,
		JobTitle: a.JobPosting?.Title ?? string.Empty,
		Department: a.JobPosting?.Department ?? string.Empty,
		CandidateId: a.CandidateId,
		CandidateName: a.Candidate?.FullName ?? string.Empty,
		CandidateEmail: a.Candidate?.Email ?? string.Empty,
		ResumeUrl: a.ResumeUrl,
		Status: a.Status,
		CoverNote: a.CoverNote,
		AiMatchScore: a.AiMatchScore,
		AiSummary: a.AiSummary,
		Notes: a.Notes,
		CreatedAtUtc: a.CreatedAtUtc
	);
}