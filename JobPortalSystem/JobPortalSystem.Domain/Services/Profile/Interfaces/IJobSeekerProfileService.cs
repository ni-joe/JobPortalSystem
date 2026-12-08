using JobPortalSystem.Domain.Services.Profile.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.Interfaces
{
  public interface IJobSeekerProfileService
    {
        // ========== JOBSEEKER PROFILE ==========

        Task<JobSeekerProfileDto> CreateProfileAsync(ProfileDto dto);

        Task<JobSeekerProfileDto?> GetProfileDetailAsync();

        Task<List<JobSeekerProfileDto>> GetMyProfilesAsync();

        Task<JobSeekerProfileDto> UpdateProfileAsync(Guid profileId, ProfileDto dto);

        Task DeleteProfileAsync(Guid profileId);

        // ========== SKILLS ==========

        Task<List<SkillDto>> GetAvailableSkillsAsync();

        //Task AddNewSkillAsync(SkillDto skill);

        Task AddSkillToMyProfileAsync(Guid profileId, Guid skillId);

        Task RemoveSkillFromMyProfileAsync(Guid profileId, Guid skillId);
        // ========== QUALIFICATIONS ==========

        Task AddQualificationAsync(Guid profileId, QualificationDto qualification);

        Task<List<QualificationDto>> GetQualificationsAsync(Guid profileId);

        Task UpdateQualificationAsync(Guid profileId, Guid qualificationId, QualificationDto qualification);

        Task DeleteQualificationAsync(Guid profileId, Guid qualificationId);
        // ========== WORK EXPERIENCES ==========

        Task AddWorkExperienceAsync(Guid profileId, WorkExperienceDto experience);

        Task<List<WorkExperienceDto>> GetWorkExperiencesAsync(Guid profileId);

        Task UpdateWorkExperienceAsync(Guid profileId, Guid experienceId, WorkExperienceDto experience);

        Task DeleteWorkExperienceAsync(Guid profileId, Guid experienceId);


        // ========== RESUME ==========

        Task AddResumeAsync(Guid profileId, ResumeDto resume);

        Task<ResumeResponseDto?> GetResumeAsync(Guid profileId);

        Task UpdateResumeAsync(Guid profileId, ResumeDto resume);

        Task DeleteResumeAsync(Guid profileId);
        Task<ResumeResponseDto> UploadResumeAsync(UploadResumeDto dto);
    }
}
