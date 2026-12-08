using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.DTOs
{
    public class JobProviderCompanyUpdateDto
    {
        [Required]
        [MaxLength(200)]
        public string LegalName { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Summary { get; set; }

        [Required]
        public Guid IndustryId { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Phone { get; set; }

        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Website { get; set; }

        [Required]
        public Guid LocationId { get; set; }
    }
}
