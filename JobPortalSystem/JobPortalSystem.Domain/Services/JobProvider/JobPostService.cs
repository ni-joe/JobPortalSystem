using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace JobPortalSystem.Domain.Services.JobProvider
{
    public class JobPostService : IJobPostService
    {
        private readonly JobPortalSystemWebApiContext _context;

        public JobPostService(JobPortalSystemWebApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<JobPostResponseDto>> GetAllAsync()
        {
            return await _context.JobPosts
                .AsNoTracking()
                .OrderByDescending(j => j.PostedDate)
                .Select(j => new JobPostResponseDto
                {
                    Id = j.Id,
                    JobTitle = j.JobTitle,
                    JobSummary = j.JobSummary,
                    PostedDate = j.PostedDate,
                    CompanyId = j.CompanyId,
                    LocationId = j.LocationId,
                    CategoryId = j.CategoryId,
                    IndustryId = j.IndustryId,
                    PostedBy = j.PostedBy
                })
                .ToListAsync();
        }

        public async Task<JobPostResponseDto?> GetByIdAsync(Guid id)
        {
            return await _context.JobPosts
                .AsNoTracking()
                .Where(j => j.Id == id)
                .Select(j => new JobPostResponseDto
                {
                    Id = j.Id,
                    JobTitle = j.JobTitle,
                    JobSummary = j.JobSummary,
                    PostedDate = j.PostedDate,
                    CompanyId = j.CompanyId,
                    LocationId = j.LocationId,
                    CategoryId = j.CategoryId,
                    IndustryId = j.IndustryId,
                    PostedBy = j.PostedBy
                })
                .FirstOrDefaultAsync();
        }

        public async Task<JobPostResponseDto> CreateAsync(JobPostCreateDto dto)
        {
            var jobPost = new JobPost
            {
                Id = Guid.NewGuid(),
                JobTitle = dto.JobTitle,
                JobSummary = dto.JobSummary,
                LocationId = dto.LocationId,
                CompanyId = dto.CompanyId,
                CategoryId = dto.CategoryId,
                IndustryId = dto.IndustryId,
                PostedBy = dto.PostedBy,
                PostedDate = DateTime.UtcNow
            };

            _context.JobPosts.Add(jobPost);
            await _context.SaveChangesAsync();

            return new JobPostResponseDto
            {
                Id = jobPost.Id,
                JobTitle = jobPost.JobTitle,
                JobSummary = jobPost.JobSummary,
                PostedDate = jobPost.PostedDate,
                CompanyId = jobPost.CompanyId,
                LocationId = jobPost.LocationId,
                CategoryId = jobPost.CategoryId,
                IndustryId = jobPost.IndustryId,
                PostedBy = jobPost.PostedBy
            };
        }

        public async Task<bool> UpdateAsync(Guid id, JobPostUpdateDto dto)
        {
            var jobPost = await _context.JobPosts.FindAsync(id);
            if (jobPost == null)
            {
                return false;
            }

            jobPost.JobTitle = dto.JobTitle;
            jobPost.JobSummary = dto.JobSummary;
            jobPost.LocationId = dto.LocationId;
            jobPost.CategoryId = dto.CategoryId;
            jobPost.IndustryId = dto.IndustryId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var jobPost = await _context.JobPosts.FindAsync(id);
            if (jobPost == null)
            {
                return false;
            }

            _context.JobPosts.Remove(jobPost);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
