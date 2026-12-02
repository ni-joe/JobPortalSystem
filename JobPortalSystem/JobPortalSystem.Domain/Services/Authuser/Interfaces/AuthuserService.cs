using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace JobPortalSystem.Domain.Services.Authuser.Interfaces
{
    public class AuthuserService:IAuthuserService
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public AuthuserService(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }
        public string GetUserId()
        {
            var user = _contextAccessor.HttpContext?.User;

            return user?.FindFirst(ClaimTypes.Sid)?.Value ?? string.Empty;
        }
    }
}

