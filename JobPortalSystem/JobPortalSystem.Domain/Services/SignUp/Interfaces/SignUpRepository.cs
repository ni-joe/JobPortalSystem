using JobPortalSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Domain.Services.SignUp.Interfaces
{
  public class SignUpRepository:ISignupRepository
    {
        private readonly JobPortalSystemWebApiContext _context;

        public SignUpRepository(JobPortalSystemWebApiContext context)
        {
            _context = context;
        }

        // Get SystemUser by Email
        public async Task<SystemUser?> GetSystemUserByEmailAsync(string email)
        {
            email = email.Trim().ToLowerInvariant();

            return await _context.SystemUsers.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
        }

        // Add SystemUser
        public async Task AddSystemUserAsync(SystemUser user)
        {
            await _context.SystemUsers.AddAsync(user);

            await _context.SaveChangesAsync();
        }

        // Update SystemUser
        public async Task UpdateSystemUserAsync(SystemUser user)
        {
            _context.SystemUsers.Update(user);

            await _context.SaveChangesAsync();
        }
        public async Task AddJobSeekerAsync(JobPortalSystem.Domain.Models.JobSeeker jobSeeker)
        {
            await _context.JobSeekers.AddAsync(jobSeeker);
            await _context.SaveChangesAsync();
        }
        public async Task AddCompanyUserAsync(CompanyUser companyUser)
        {
            await _context.CompanyUsers.AddAsync(companyUser);
            await _context.SaveChangesAsync();
        }
        public async Task<Guid?> GetJobSeekerIdByUserIdAsync(Guid userId)
        {
            return await _context.JobSeekers
                .Where(j => j.SystemUserId == userId)
                .Select(j => (Guid?)j.Id)
                .FirstOrDefaultAsync();
        }
    }
}
