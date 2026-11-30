using JobPortalSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Login.Interfaces
{
    public interface ILogin1Repository
    {
        Task<AuthUser?> GetUserByEmailAsync(string email);
    }
}
