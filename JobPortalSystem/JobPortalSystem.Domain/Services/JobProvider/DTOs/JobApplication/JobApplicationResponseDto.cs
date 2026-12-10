using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.DTOs.JobApplication
{
    public class JobApplicationResponseDto
    {
        public Guid Id { get; set; }
        public Guid JobPostId { get; set; }
        public Guid Applicant { get; set; }
        public Guid ResumeId { get; set; }
        public string? CoverLetter { get; set; }
        public DateTime DateSubmitted { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? LastUpdated { get; set; }
    }
}
