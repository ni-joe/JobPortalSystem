using JobPortalSystem.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Domain.Services.Authuser.Interfaces
{
   public class AuthuserRepository:IAuthuserRepository
    {
        private readonly JobPortalSystemWebApiContext _context;
        private readonly IConfiguration _configuration;

        public AuthuserRepository(JobPortalSystemWebApiContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // Get AuthUser by Email
        public async Task<AuthUser?> GetAuthUserByEmailAsync(string email)
        {
            email = email.Trim().ToLowerInvariant();

            return await _context.AuthUsers
                .Include(u => u.SystemUser)
                .FirstOrDefaultAsync(u => u.UserName == email);
        }

        // Add AuthUser
        public async Task<AuthUser> AddAuthUserAsync(AuthUser user)
        {
            await _context.AuthUsers.AddAsync(user);
            await _context.SaveChangesAsync();

            return user;
        }
        //Create Token
        public string? CreateToken(AuthUser user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (user.SystemUser == null)
                throw new InvalidOperationException("SystemUser details not loaded.");

            string? tokenSecret = _configuration["AuthSettings:Token"];

            if (string.IsNullOrEmpty(tokenSecret))
                throw new InvalidOperationException("Token secret is missing.");

            List<Claim> claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.SystemUser.FirstName),
        new Claim(ClaimTypes.Email, user.SystemUser.Email),
        new Claim("UserId", user.SystemUser.Id.ToString()),
        new Claim(ClaimTypes.Role, user.SystemUser.Role.ToString())
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(tokenSecret));

            var creds = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
