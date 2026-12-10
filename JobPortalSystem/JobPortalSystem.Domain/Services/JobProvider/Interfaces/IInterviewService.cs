using JobPortalSystem.Domain.Services.JobProvider.DTOs.Interview;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.Interfaces
{
    public interface IInterviewService
    {
        Task<IEnumerable<InterviewResponseDto>> GetAllAsync();
        Task<InterviewResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<InterviewResponseDto>> GetByCompanyUserAsync(Guid companyId);
        Task<InterviewResponseDto> CreateAsync(InterviewScheduleCreateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
