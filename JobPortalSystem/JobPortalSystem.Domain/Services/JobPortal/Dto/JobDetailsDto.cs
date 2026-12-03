using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobPortal.Dto
{
public class JobDetailsDto
    {
        public Guid Id { get; set; }

        public string JobTitle { get; set; } = string.Empty;

        public string JobSummary { get; set; } = string.Empty;

        public Guid LocationId { get; set; }

        public string? LocationName { get; set; }

        public Guid CompanyId { get; set; }

        public string? CompanyName { get; set; }

        public Guid CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public Guid IndustryId { get; set; }

        public string? IndustryName { get; set; }

        public DateTime PostedDate { get; set; }
    }
}
