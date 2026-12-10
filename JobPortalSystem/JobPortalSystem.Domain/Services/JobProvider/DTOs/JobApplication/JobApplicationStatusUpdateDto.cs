using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.DTOs.JobApplication
{
    public class JobApplicationStatusUpdateDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
