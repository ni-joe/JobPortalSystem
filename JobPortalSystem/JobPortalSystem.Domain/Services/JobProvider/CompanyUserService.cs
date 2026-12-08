using JobPortalSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using JobPortalSystem.Domain.Enums;

namespace JobPortalSystem.Domain.Services.JobProvider
{
    public class CompanyUserService : ICompanyUserService
    {
        private readonly JobPortalSystemWebApiContext _context;

        public CompanyUserService(JobPortalSystemWebApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CompanyUserResponseDto>> GetAllAsync()
        {
            return await _context.CompanyUsers
                .AsNoTracking()
                .Select(u => MapToResponseDto(u))
                .ToListAsync();
        }

        public async Task<CompanyUserResponseDto?> GetByIdAsync(Guid id)
        {
            var user = await _context.CompanyUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);

            return user == null ? null : MapToResponseDto(user);
        }

        public async Task<CompanyUserResponseDto> CreateAsync(CompanyUserCreateDto dto)
        {
            var user = new CompanyUser
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Role = Enum.Parse<Role>(dto.Role, ignoreCase: true),
                SystemUserId = dto.SystemUserId,
                UserName = dto.UserName,
                Email = dto.Email,
                Phone = dto.Phone,
                Company = dto.Company
            };

            _context.CompanyUsers.Add(user);
            await _context.SaveChangesAsync();

            return MapToResponseDto(user);
        }

        public async Task<bool> UpdateAsync(Guid id, CompanyUserUpdateDto dto)
        {
            var user = await _context.CompanyUsers.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Role = Enum.Parse<Role>(dto.Role, ignoreCase: true);
            user.SystemUserId = dto.SystemUserId;
            user.UserName = dto.UserName;
            user.Email = dto.Email;
            user.Phone = dto.Phone;
            user.Company = dto.Company;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var user = await _context.CompanyUsers.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            _context.CompanyUsers.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        private static CompanyUserResponseDto MapToResponseDto(CompanyUser user)
        {
            return new CompanyUserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.ToString(),
                SystemUserId = user.SystemUserId,
                UserName = user.UserName,
                Email = user.Email,
                Phone = user.Phone,
                Company = user.Company
            };
        }
    }
}
