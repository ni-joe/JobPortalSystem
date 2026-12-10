using JobPortalSystem.Domain.Services.JobProvider.DTOs.JobApplication;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.Interfaces
{
    public interface IJobApplicationService
    {
        Task<IEnumerable<JobApplicationResponseDto>> GetAllAsync();
        Task<JobApplicationResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<JobApplicationResponseDto>> GetByJobIdAsync(Guid jobId);
        Task<JobApplicationResponseDto> CreateAsync(JobApplicationCreateDto dto);
        Task<bool> UpdateStatusAsync(Guid id, JobApplicationStatusUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
