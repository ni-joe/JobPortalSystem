using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobPortal.Dto
{
    public class SavedJobDto
    {
        public Guid Id { get; set; }

        public Guid JobPostId { get; set; }

        public string JobTitle { get; set; } = string.Empty;

        public string? CompanyName { get; set; }

        public string? LocationName { get; set; }

        public DateTime DateSaved { get; set; }
    }
}
