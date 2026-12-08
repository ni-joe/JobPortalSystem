using JobPortalSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.Interfaces
{
 public interface IJobSeekerProfileRepository
    {
        // ========== JOBSEEKER PROFILE ==========
        Task<AuthUser?> GetAuthUserBySystemUserIdAsync(Guid userId);
   
        Task AddProfileAsync(JobSeekerProfile profile);

        Task<JobSeekerProfile?> GetJobSeekerProfileByIds(Guid jobseekerId, Guid profileId);
        Task<JobSeekerProfile?> GetProfileByIdAsync(Guid profileId);
        Task<JobSeekerProfile?> GetProfiledetailAsync(Guid jobseekerId);

        Task<List<JobSeekerProfile>> GetProfilesByJobSeekerIdAsync(Guid jobSeekerId);

        Task UpdateJobSeekerProfileAsync(JobSeekerProfile profile);
        Task<JobSeekerProfile?> GetProfileByJobSeekerIdAsync(Guid jobSeekerId);
        Task DeleteProfileAsync(Guid profileId);
        // ========== SKILLS ==========

        //Task AddSkillAsync(Skill skill);
        Task<List<Skill>> GetSkillsByIdsAsync(List<Guid> skillIds);
        Task<List<Skill>> GetSkillsForProfile();

        Task AddSkillToProfile(Guid profileId, Guid skillId);

        Task RemoveSkillFromProfile(Guid profileId, Guid skillId);
        // ========== QUALIFICATIONS ==========

        Task AddQualificationsToProfile(Guid profileId, Qualification qualification);

        Task<List<Qualification>> GetQualification(Guid profileId);

        Task UpdateQualificationAsync(Qualification qualification);

        Task DeleteQualificationAsync(Guid profileId, Guid qualificationId);
        // ========== WORK EXPERIENCES ==========

        Task AddWorkExperienceToProfile(Guid profileId, WorkExperience workExperience);

        Task<List<WorkExperience>> GetWorkExperiences(Guid profileId);

        Task UpdateWorkExperienceAsync(WorkExperience experience);

        Task DeleteWorkExperienceAsync(Guid profileId, Guid experienceId);
        // ========== RESUME ==========

        Task AddResumeAsync(Guid profileId, Resume resume);

        Task<Resume?> GetResumeByProfileIdAsync(Guid profileId);

        Task UpdateResumeAsync(Guid profileId, Resume resume);

        Task DeleteResumeAsync(Guid profileId);

    
}
}
