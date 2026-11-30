using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.Authuser.Interfaces;
using JobPortalSystem.Domain.Services.Login.DTOs;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Login.Interfaces
{
   public class LoginService:ILogin1Service
    {
        private readonly ILogin1Repository _loginRepository;
        private readonly IAuthuserRepository _authUserRepository;

        public LoginService(ILogin1Repository loginRepository, IAuthuserRepository authUserRepository)
        {
            _loginRepository = loginRepository;
            _authUserRepository = authUserRepository;
        }
        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _loginRepository.GetUserByEmailAsync(dto.Email);

            if (user == null || user.SystemUser == null ||
                string.IsNullOrEmpty(user.Password))
                return null;

            if (!user.SystemUser.IsEmailVerified)
                return null;

            var passwordHasher = new PasswordHasher<AuthUser>();

            var result = passwordHasher.VerifyHashedPassword(user, user.Password, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                return null;

            var token = _authUserRepository.CreateToken(user);

            return new LoginResponseDto
            {
                Token = token,
                UserId = user.SystemUser.Id,
                Email = user.SystemUser.Email,
                Role = user.SystemUser.Role.ToString()
            };
        }
    }
}
