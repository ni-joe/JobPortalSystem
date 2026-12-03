using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.DTOs
{
    public class WorkExperienceDto
    {
        public Guid? Id { get; set; }
        public string JobTitle { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public string? Summary { get; set; }

        public DateTime ServiceStart { get; set; }

        public DateTime? ServiceEnd { get; set; }
    }
}
