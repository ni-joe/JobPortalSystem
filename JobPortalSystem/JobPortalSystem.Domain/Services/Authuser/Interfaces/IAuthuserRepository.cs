using System;
using System.Collections.Generic;
using System.Text;
using JobPortalSystem.Domain.Models;

namespace JobPortalSystem.Domain.Services.Authuser.Interfaces
{
    public interface IAuthuserRepository
    {
        Task<AuthUser?> GetAuthUserByEmailAsync(string email);

        Task<AuthUser> AddAuthUserAsync(AuthUser user);
        string? CreateToken(AuthUser user);
    }
}
