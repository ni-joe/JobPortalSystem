using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Login.DTOs
{
   public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;

        public Guid UserId { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}
