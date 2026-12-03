using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.Interfaces
{
    public interface IJobPostService
    {
        Task<IEnumerable<JobPostResponseDto>> GetAllAsync();
        Task<JobPostResponseDto?> GetByIdAsync(Guid id);
        Task<JobPostResponseDto> CreateAsync(JobPostCreateDto dto);
        Task<bool> UpdateAsync(Guid id, JobPostUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
