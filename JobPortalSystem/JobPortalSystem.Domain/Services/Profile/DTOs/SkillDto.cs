using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.DTOs
{
   public class SkillDto
    {
        public Guid SkillId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
