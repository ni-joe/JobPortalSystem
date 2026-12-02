using JobPortalSystem.Domain.Services.SignUp.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.SignUp.Interfaces
{
   public interface ISignUpService
    {
        Task<string> RegisterAsync(RegisterDto dto);
        Task<bool> VerifyEmailAsync(VerifyEmailDto dto);
        Task<bool> SetPasswordAsync(SetPasswordDto dto);
    }
}
