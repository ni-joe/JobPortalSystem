using JobPortalSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobPortal.Dto
{
public class JobApplicationDto
    {
        public Guid Id { get; set; }

        public Guid JobPostId { get; set; }

        public string JobTitle { get; set; } = string.Empty;

        public Guid ResumeId { get; set; }

        public string? ResumeTitle { get; set; }

        public string? CoverLetter { get; set; }

        public DateTime DateSubmitted { get; set; }

        public Status Status { get; set; }

        public DateTime? LastUpdated { get; set; }
    }
}
