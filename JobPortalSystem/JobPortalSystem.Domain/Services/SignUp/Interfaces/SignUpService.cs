

using JobPortalSystem .Domain.Helpers;
using JobPortalSystem.  Domain.Models;
using JobPortalSystem.Domain.Services.Email;
using JobPortalSystem.Domain.Services;
using JobPortalSystem.Domain.Services.SignUp.DTOs ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using JobPortalSystem.Domain.Enums;
using JobPortalSystem.Domain.Services.Email.Interface;
using JobPortalSystem.Domain.Services.Authuser.Interfaces;

namespace JobPortalSystem.Domain.Services.SignUp.Interfaces
{
    public class SignUpService:ISignUpService
    {
        private readonly ISignupRepository _signuprepository;
        private readonly IEmailService _emailService;
        private readonly IAuthuserRepository _authuserRepository;

        public SignUpService(ISignupRepository authRepository, IEmailService emailService, IAuthuserRepository authuserRepository)
        {
            _signuprepository = authRepository;
            _emailService = emailService;
            _authuserRepository = authuserRepository;
        }



        // STEP 1: REGISTER USER
        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            string email = dto.Email.Trim().ToLowerInvariant();

            // Check whether email already exists
            var existingUser = await _signuprepository.GetSystemUserByEmailAsync(email);

            if (existingUser != null)
            {
                return "Email already registered.";
            }

            // Generate a secure verification token
            string token = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

            // Create SystemUser
            var user = new SystemUser
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName?.Trim(),
                Email = email,
                Phone = dto.Phone.Trim(),

                Role = dto.Role,

                IsEmailVerified = false,
                VerificationTokenHash = HashToken(token),
                TokenExpiry = DateTime.UtcNow.AddMinutes(10)
            };

            // Save registration details
            await _signuprepository.AddSystemUserAsync(user);

            // Send verification email
            var mailRequest = new MailRequest
            {
                ToEmail = email,
                Subject = "JobPortalSystem - Email Verification",
                Body = $"""
        <h2>Welcome to JobPortalSystem!</h2>
        <p>Your email verification token is:</p>
        <h3>{token}</h3>
        <p>This token expires in 10 minutes.</p>
        """
            };

            await _emailService.SendEmailAsync(mailRequest);

            return "Registration successful. Please check your email.";
        }

        private string HashToken(string token)
        {
            using var sha256 = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = sha256.ComputeHash(bytes);

            return Convert.ToHexString(hash);
        }
        // STEP 2: VERIFY EMAIL
        public async Task<bool> VerifyEmailAsync(VerifyEmailDto dto)
        {
            string email = dto.Email.Trim().ToLowerInvariant();

            var user = await _signuprepository.GetSystemUserByEmailAsync(email);

            if (user == null || user.IsEmailVerified)
                return false;

            if (string.IsNullOrWhiteSpace(user.VerificationTokenHash) ||
                user.TokenExpiry == null ||
                user.TokenExpiry <= DateTime.UtcNow)
                return false;

            string submittedHash = HashToken(dto.Token);

            byte[] submittedBytes = Convert.FromHexString(submittedHash);

            byte[] storedBytes = Convert.FromHexString(user.VerificationTokenHash);

            if (!CryptographicOperations.FixedTimeEquals(
                submittedBytes, storedBytes))
                return false;

            user.IsEmailVerified = true;

            user.VerificationTokenHash = null;
            user.TokenExpiry = null;

            await _signuprepository.UpdateSystemUserAsync(user);

            return true;
        }
        //Password Set//
        public async Task<bool> SetPasswordAsync(SetPasswordDto dto)
        {
            if (dto == null ||
        string.IsNullOrWhiteSpace(dto.Email) ||
        string.IsNullOrWhiteSpace(dto.Password) ||
        string.IsNullOrWhiteSpace(dto.ConfirmPassword))
            {
                return false;
            }

            if (dto.Password != dto.ConfirmPassword)
                return false;

            string email = dto.Email.Trim().ToLowerInvariant();

            // Get registered SystemUser
            var user = await _signuprepository.GetSystemUserByEmailAsync(email);

            if (user == null || !user.IsEmailVerified)
                return false;

            // Check whether AuthUser already exists
            var existingAuthUser = await _authuserRepository.GetAuthUserByEmailAsync(email);

            if (existingAuthUser != null)
                return false;

            // Create AuthUser
            var authUser = new AuthUser
            {
                Id = Guid.NewGuid(),
                SystemUserId = user.Id,
                UserName = email
            };

            // Hash password
            var passwordHasher = new PasswordHasher<AuthUser>();

            authUser.Password = passwordHasher.HashPassword(authUser, dto.Password);

            // Save AuthUser
            await _authuserRepository.AddAuthUserAsync(authUser);

            // Create JobSeeker if role is JOB_SEEKER
            if (user.Role == Enums.Role.JOB_SEEKER)
            {
                var jobSeeker = new JobPortalSystem.Domain.Models.JobSeeker
                {
                    Id = Guid.NewGuid(),
                    SystemUserId = user.Id,
                    Role = Enums.Role.JOB_SEEKER
                };

                await _signuprepository.AddJobSeekerAsync(jobSeeker);
            }

            else if (user.Role == Enums.Role.JOB_PROVIDER)
            {
                var companyUser = new CompanyUser
                {
                    Id = Guid.NewGuid(),
                    SystemUserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Phone = user.Phone,
                    Role = Enums.Role.JOB_PROVIDER
                };

                await _signuprepository.AddCompanyUserAsync(companyUser);
            }

            return true;
        }
    }

}
