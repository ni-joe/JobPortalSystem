using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobProvider.DTOs
{
    public class JobProviderCompanyResponseDto
    {
        public Guid Id { get; set; }
        public string LegalName { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public Guid IndustryId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Address { get; set; } = string.Empty;
        public string? Website { get; set; }
        public Guid LocationId { get; set; }
    }
}
