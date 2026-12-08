using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.Interfaces
{
    public interface ICompanyUserService
    {
        Task<IEnumerable<CompanyUserResponseDto>> GetAllAsync();
        Task<CompanyUserResponseDto?> GetByIdAsync(Guid id);
        Task<CompanyUserResponseDto> CreateAsync(CompanyUserCreateDto dto);
        Task<bool> UpdateAsync(Guid id, CompanyUserUpdateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
