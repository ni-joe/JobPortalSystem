using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.DTOs
{
  public class JobSeekerProfileDto
    {
        public Guid Id { get; set; }

        public string? UserName { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string? LastName { get; set; }

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        //public byte[]? Image { get; set; }

        public string? ProfileName { get; set; }

        public string? ProfileSummary { get; set; }

        public string Role { get; set; } = string.Empty;

        public List<QualificationDto> Qualifications { get; set; }
            = new();

        public List<WorkExperienceDto> WorkExperiences { get; set; }
            = new();

        public List<SkillDto> Skills { get; set; }
            = new();

        public ResumeDto? Resume { get; set; }
    }
}
