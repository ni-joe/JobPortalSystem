using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.Interfaces
{
    public interface IJobProviderCompanyService
    {
        Task<IEnumerable<JobProviderCompanyResponseDto>> GetAllAsync();
        Task<JobProviderCompanyResponseDto?> GetByIdAsync(Guid id);
        Task<JobProviderCompanyResponseDto> CreateAsync(JobProviderCompanyCreateDto dto);
        Task<bool> UpdateAsync(Guid id, JobProviderCompanyUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
