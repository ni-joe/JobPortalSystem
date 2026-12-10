using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.DTOs.JobApplication
{
    public class JobApplicationCreateDto
    {
        [Required]
        public Guid JobPostId { get; set; }

        [Required]
        public Guid Applicant { get; set; }

        [Required]
        public Guid ResumeId { get; set; }

        [MaxLength(2000)]
        public string? CoverLetter { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
