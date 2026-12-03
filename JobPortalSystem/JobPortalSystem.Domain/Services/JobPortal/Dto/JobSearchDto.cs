using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobPortal.Dto
{
public class JobSearchDto
    {
        public string? SearchTerm { get; set; }

        public Guid? LocationId { get; set; }

        public Guid? CategoryId { get; set; }

        public Guid? IndustryId { get; set; }
    }
}
