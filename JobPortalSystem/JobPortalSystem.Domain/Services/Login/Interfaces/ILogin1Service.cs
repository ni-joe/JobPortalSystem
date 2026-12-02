using JobPortalSystem.Domain.Services.Login.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Login.Interfaces
{
  public interface ILogin1Service
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto dto);
    }
}
