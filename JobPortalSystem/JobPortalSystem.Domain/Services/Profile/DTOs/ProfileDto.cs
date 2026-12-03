using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.DTOs
{
 public class ProfileDto
    {
        public string? ProfileName { get; set; }

        public string? ProfileSummary { get; set; }

        //public byte[]? Image { get; set; }

        public List<QualificationDto> Qualifications { get; set; }
            = new();

        public List<WorkExperienceDto> WorkExperiences { get; set; }
            = new();

        public List<Guid> SkillIds { get; set; } = new();

        public ResumeDto? Resume { get; set; }
    }
}
