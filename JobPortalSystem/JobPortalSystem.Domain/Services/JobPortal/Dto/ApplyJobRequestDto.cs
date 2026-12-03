using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobPortal.Dto
{
   public class ApplyJobRequestDto
    {
        public Guid JobPostId { get; set; }

        public Guid ResumeId { get; set; }

        public string? CoverLetter { get; set; }
    }
}
