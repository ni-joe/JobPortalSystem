using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.DTOs
{
   public class ResumeDto
    {
        public string? Title { get; set; }

        public byte[]? FileData { get; set; }
    }
}
