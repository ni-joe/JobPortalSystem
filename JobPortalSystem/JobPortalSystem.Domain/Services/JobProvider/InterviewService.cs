using JobPortalSystem.Domain.Enums;
using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.JobProvider.DTOs.Interview;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Domain.Services.JobProvider
{
    public class InterviewService : IInterviewService
    {
        private readonly JobPortalSystemWebApiContext _context;

        public InterviewService(JobPortalSystemWebApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InterviewResponseDto>> GetAllAsync()
        {
            var interviews = await _context.Interviews
                .AsNoTracking()
                .ToListAsync();

            return interviews.Select(MapToResponseDto);
        }

        public async Task<InterviewResponseDto?> GetByIdAsync(Guid id)
        {
            var interview = await _context.Interviews
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);

            return interview == null ? null : MapToResponseDto(interview);
        }

        public async Task<IEnumerable<InterviewResponseDto>> GetByCompanyUserAsync(Guid companyId)
        {
            var interviews = await _context.Interviews
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId)
                .ToListAsync();

            return interviews.Select(MapToResponseDto);
        }

        public async Task<InterviewResponseDto> CreateAsync(InterviewScheduleCreateDto dto)
        {
            var status = string.IsNullOrWhiteSpace(dto.Status)
                ? Status.SHEDULED
                : Enum.Parse<Status>(dto.Status, ignoreCase: true);

            var interview = new Interview
            {
                Id = Guid.NewGuid(),
                JobId = dto.JobId,
                Interviewee = dto.Interviewee,
                ApplicationId = dto.ApplicationId,
                Date = dto.Date,
                ScheduledBy = dto.ScheduledBy,
                CompanyId = dto.CompanyId,
                MeetingLink = dto.MeetingLink,
                Notes = dto.Notes,
                Status = status
            };

            _context.Interviews.Add(interview);
            await _context.SaveChangesAsync();

            return MapToResponseDto(interview);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var interview = await _context.Interviews.FindAsync(id);
            if (interview == null)
            {
                return false;
            }

            _context.Interviews.Remove(interview);
            await _context.SaveChangesAsync();
            return true;
        }

        private static InterviewResponseDto MapToResponseDto(Interview interview)
        {
            return new InterviewResponseDto
            {
                Id = interview.Id,
                JobId = interview.JobId,
                Interviewee = interview.Interviewee,
                ApplicationId = interview.ApplicationId,
                Date = interview.Date,
                ScheduledBy = interview.ScheduledBy,
                CompanyId = interview.CompanyId,
                MeetingLink = interview.MeetingLink,
                Notes = interview.Notes,
                Status = interview.Status.ToString()
            };
        }
    }
}
