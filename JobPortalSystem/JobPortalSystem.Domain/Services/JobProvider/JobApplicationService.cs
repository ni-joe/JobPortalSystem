using JobPortalSystem.Domain.Enums;
using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.JobProvider.DTOs.JobApplication;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;

namespace JobPortalSystem.Domain.Services.JobProvider
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly JobPortalSystemWebApiContext _context;

        public JobApplicationService(JobPortalSystemWebApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<JobApplicationResponseDto>> GetAllAsync()
        {
            var applications = await _context.JobApplications
                .AsNoTracking()
                .ToListAsync();

            return applications.Select(MapToResponseDto);
        }

        public async Task<JobApplicationResponseDto?> GetByIdAsync(Guid id)
        {
            var application = await _context.JobApplications
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            return application == null ? null : MapToResponseDto(application);
        }

        public async Task<IEnumerable<JobApplicationResponseDto>> GetByJobIdAsync(Guid jobId)
        {
            var applications = await _context.JobApplications
                .AsNoTracking()
                .Where(a => a.JobPostId == jobId)
                .ToListAsync();

            return applications.Select(MapToResponseDto);
        }

        public async Task<JobApplicationResponseDto> CreateAsync(JobApplicationCreateDto dto)
        {
            var application = new JobApplication
            {
                Id = Guid.NewGuid(),
                JobPostId = dto.JobPostId,
                Applicant = dto.Applicant,
                ResumeId = dto.ResumeId,
                CoverLetter = dto.CoverLetter,
                DateSubmitted = DateTime.UtcNow,
                Status = Enum.Parse<Status>(dto.Status, ignoreCase: true),
                LastUpdated = null
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            return MapToResponseDto(application);
        }

        public async Task<bool> UpdateStatusAsync(Guid id, JobApplicationStatusUpdateDto dto)
        {
            var application = await _context.JobApplications.FindAsync(id);
            if (application == null)
            {
                return false;
            }

            application.Status = Enum.Parse<Status>(dto.Status, ignoreCase: true);
            application.LastUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var application = await _context.JobApplications.FindAsync(id);
            if (application == null)
            {
                return false;
            }

            _context.JobApplications.Remove(application);
            await _context.SaveChangesAsync();
            return true;
        }

        private static JobApplicationResponseDto MapToResponseDto(JobApplication application)
        {
            return new JobApplicationResponseDto
            {
                Id = application.Id,
                JobPostId = application.JobPostId,
                Applicant = application.Applicant,
                ResumeId = application.ResumeId,
                CoverLetter = application.CoverLetter,
                DateSubmitted = application.DateSubmitted,
                Status = application.Status.ToString(),
                LastUpdated = application.LastUpdated
            };
        }
    }
}
