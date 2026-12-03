using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.DTOs
{
 public class QualificationDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
