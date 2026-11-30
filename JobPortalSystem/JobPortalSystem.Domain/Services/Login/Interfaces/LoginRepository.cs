using JobPortalSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Domain.Services.Login.Interfaces
{
    public class LoginRepository:ILogin1Repository
    {
        private readonly JobPortalSystemWebApiContext _context;

        public LoginRepository(JobPortalSystemWebApiContext context)
        {
            _context = context;
        }

        public async Task<AuthUser?> GetUserByEmailAsync(string email)
        {
            email = email.Trim().ToLowerInvariant();

            return await _context.AuthUsers.Include(u => u.SystemUser).FirstOrDefaultAsync(u => u.UserName == email);
        }
    }
}

