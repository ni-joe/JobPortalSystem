using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.DTOs
{
   public class UpdateProfileDto
    {
        public string? ProfileName { get; set; }

        public string? ProfileSummary { get; set; }

        public List<QualificationDto>? Qualifications { get; set; }

        public List<WorkExperienceDto>? WorkExperiences { get; set; }

        public List<Guid>? SkillIds { get; set; }

       
    }
}
