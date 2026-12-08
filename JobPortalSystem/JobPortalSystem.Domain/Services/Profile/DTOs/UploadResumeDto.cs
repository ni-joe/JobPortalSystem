using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.DTOs
{
    public class UploadResumeDto
    {
        public string? Title { get; set; }

        public IFormFile? File { get; set; }
    }
}
