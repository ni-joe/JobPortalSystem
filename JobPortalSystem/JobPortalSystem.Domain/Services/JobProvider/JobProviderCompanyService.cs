using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider
{
    public class JobProviderCompanyService : IJobProviderCompanyService
    {
        private readonly JobPortalSystemWebApiContext _context;

        public JobProviderCompanyService(JobPortalSystemWebApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<JobProviderCompanyResponseDto>> GetAllAsync()
        {
            return await _context.JobProviderCompanies
                .AsNoTracking()
                .Select(c => MapToResponseDto(c))
                .ToListAsync();
        }

        public async Task<JobProviderCompanyResponseDto?> GetByIdAsync(Guid id)
        {
            var company = await _context.JobProviderCompanies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            return company == null ? null : MapToResponseDto(company);
        }

        public async Task<JobProviderCompanyResponseDto> CreateAsync(JobProviderCompanyCreateDto dto)
        {
            var company = new JobProviderCompany
            {
                Id = Guid.NewGuid(),
                LegalName = dto.LegalName,
                Summary = dto.Summary,
                IndustryId = dto.IndustryId,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Website = dto.Website,
                LocationId = dto.LocationId
            };

            _context.JobProviderCompanies.Add(company);
            await _context.SaveChangesAsync();

            return MapToResponseDto(company);
        }

        public async Task<bool> UpdateAsync(Guid id, JobProviderCompanyUpdateDto dto)
        {
            var company = await _context.JobProviderCompanies.FindAsync(id);
            if (company == null)
            {
                return false;
            }

            company.LegalName = dto.LegalName;
            company.Summary = dto.Summary;
            company.IndustryId = dto.IndustryId;
            company.Email = dto.Email;
            company.Phone = dto.Phone;
            company.Address = dto.Address;
            company.Website = dto.Website;
            company.LocationId = dto.LocationId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var company = await _context.JobProviderCompanies.FindAsync(id);
            if (company == null)
            {
                return false;
            }

            _context.JobProviderCompanies.Remove(company);
            await _context.SaveChangesAsync();
            return true;
        }

        private static JobProviderCompanyResponseDto MapToResponseDto(JobProviderCompany company)
        {
            return new JobProviderCompanyResponseDto
            {
                Id = company.Id,
                LegalName = company.LegalName,
                Summary = company.Summary,
                IndustryId = company.IndustryId,
                Email = company.Email,
                Phone = company.Phone,
                Address = company.Address,
                Website = company.Website,
                LocationId = company.LocationId
            };
        }
    }
}
