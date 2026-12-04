using JobPortalSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.SignUp.Interfaces
{
   public interface ISignupRepository
    {
        Task<SystemUser?> GetSystemUserByEmailAsync(string email);

        Task AddSystemUserAsync(SystemUser user);
        Task UpdateSystemUserAsync(SystemUser user);
        Task AddJobSeekerAsync(JobPortalSystem.Domain.Models.JobSeeker jobSeeker);
        Task AddCompanyUserAsync(CompanyUser companyUser);
        Task<Guid?> GetJobSeekerIdByUserIdAsync(Guid userId);
    }
}
