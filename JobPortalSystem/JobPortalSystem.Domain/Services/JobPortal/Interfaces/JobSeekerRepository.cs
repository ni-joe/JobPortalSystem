using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.JobPortal.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using JobPortalSystem.Domain.Services.JobPortal.Dto;


namespace JobPortalSystem.Domain.Services.JobPoratl.Interfaces
{
public class JobSeekerRepository:IJobseekerRepository
    {
        private readonly JobPortalSystemWebApiContext _context;

        public JobSeekerRepository(JobPortalSystemWebApiContext context)
        {
            _context = context;
        }

        // ==========================================
        // JOB SEARCH
        // ==========================================

        public async Task<List<JobPost>> GetJobsAsync()
        {
            return await _context.JobPosts
                .Include(j => j.Location)
                .Include(j => j.Company)
                .Include(j => j.JobCategory)
                .Include(j => j.Industry)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();
        }

        public async Task<List<JobPost>> SearchJobsAsync(JobSearchDto dto)
        {
            var query = _context.JobPosts
                .Include(j => j.Location)
                .Include(j => j.Company)
                .Include(j => j.JobCategory)
                .Include(j => j.Industry)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
            {
                query = query.Where(j => j.JobTitle.Contains(dto.SearchTerm) || j.JobSummary.Contains(dto.SearchTerm));
            }

            if (dto.LocationId.HasValue)
            {
                query = query.Where(j => j.LocationId == dto.LocationId.Value);
            }

            if (dto.CategoryId.HasValue)
            {
                query = query.Where(j => j.CategoryId == dto.CategoryId.Value);
            }

            if (dto.IndustryId.HasValue)
            {
                query = query.Where(j => j.IndustryId == dto.IndustryId.Value);
            }

            return await query
                .OrderByDescending(j => j.PostedDate).ToListAsync();
        }

        public async Task<JobPost?> GetJobByIdAsync(Guid jobPostId)
        {
            return await _context.JobPosts
                .Include(j => j.Location)
                .Include(j => j.Company)
                .Include(j => j.JobCategory)
                .Include(j => j.Industry)
                .FirstOrDefaultAsync(j => j.Id == jobPostId);
        }
        // ==========================================
        // SAVED JOB
        // ==========================================

        public async Task AddSavedJobAsync(SavedJob savedJob)
        {
            await _context.SavedJobs.AddAsync(savedJob);
            await _context.SaveChangesAsync();
        }

        public async Task<List<SavedJob>> GetSavedJobsAsync(Guid jobSeekerId)
        {
            return await _context.SavedJobs
                .Where(s => s.SavedBy == jobSeekerId).Include(s => s.JobPost).ThenInclude(j => j.Company)
                .Include(s => s.JobPost).ThenInclude(j => j.Location).OrderByDescending(s => s.DateSaved)
                .ToListAsync();
        }
        public async Task<SavedJob?> GetSavedJobAsync(Guid jobSeekerId, Guid jobPostId)
        {
            return await _context.SavedJobs.FirstOrDefaultAsync(s => s.SavedBy == jobSeekerId && s.Job == jobPostId);
        }

        public async Task DeleteSavedJobAsync(SavedJob savedJob)
        {
            _context.SavedJobs.Remove(savedJob);
            await _context.SaveChangesAsync();
        }

        // ==========================================
        // JOB APPLICATION
        // ==========================================

        public async Task AddApplicationAsync(JobApplication application)
        {
            await _context.JobApplications.AddAsync(application);
            await _context.SaveChangesAsync();
        }

        public async Task<List<JobApplication>> GetMyApplicationsAsync(Guid jobSeekerId)
        {
            return await _context.JobApplications
                .Where(a => a.Applicant == jobSeekerId)
                .Include(a => a.JobPost)
                .Include(a => a.Resume)
                .OrderByDescending(a => a.DateSubmitted)
                .ToListAsync();
        }
        public async Task<JobApplication?> GetExistingApplicationAsync(Guid jobSeekerId, Guid jobPostId)
        {
            return await _context.JobApplications.FirstOrDefaultAsync(a => a.Applicant == jobSeekerId && a.JobPostId == jobPostId);
        }
        public async Task<JobApplication?> GetApplicationByIdAsync(Guid applicationId, Guid jobSeekerId)
        {
            return await _context.JobApplications.Include(a => a.JobPost).Include(a => a.Resume).FirstOrDefaultAsync(a => a.Id == applicationId && a.Applicant == jobSeekerId);

        }
        public async Task DeleteApplicationAsync(JobApplication application)
        {
            _context.JobApplications.Remove(application);
            await _context.SaveChangesAsync();
        }
        public async Task<Guid?> GetJobSeekerIdByUserIdAsync(Guid userId)
        {
            return await _context.JobSeekers
                .Where(j => j.SystemUserId == userId)
                .Select(j => (Guid?)j.Id)
                .FirstOrDefaultAsync();
        }
        // ==========================================
        // INTERVIEW SCHEDULE
        // ==========================================

        public async Task<List<Interview>> GetInterviewScheduleAsync(
            Guid jobSeekerId)
        {
            return await _context.Interviews
                .Where(i => i.Interviewee == jobSeekerId)
                .Include(i => i.Job)
                .Include(i => i.Application)
                .Include(i => i.Company)
                .OrderBy(i => i.Date)
                .ToListAsync();
        }
    }

}
