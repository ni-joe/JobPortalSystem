using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.Profile.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.Interfaces
{
  public class JobSeekerProfileRepository:IJobSeekerProfileRepository
    {
        private readonly JobPortalSystemWebApiContext _context;

        public JobSeekerProfileRepository(JobPortalSystemWebApiContext context)
        {
            _context = context;
        }

        // =====================================================
        // JOBSEEKER PROFILE
        // =====================================================
        public async Task<AuthUser?> GetAuthUserBySystemUserIdAsync(Guid userId)
        {
            return await _context.AuthUsers
                .Include(u => u.SystemUser)
                .FirstOrDefaultAsync(u => u.SystemUserId == userId);
        }
        public async Task<Guid?> GetJobSeekerIdByUserIdAsync(Guid userId)
        {
            return await _context.JobSeekers
                .Where(j => j.SystemUserId == userId)
                .Select(j => (Guid?)j.Id)
                .FirstOrDefaultAsync();
        }
        public async Task<JobSeekerProfile?> GetProfileByJobSeekerIdAsync( Guid jobSeekerId)
        {
            return await _context.JobSeekerProfiles .FirstOrDefaultAsync(p => p.JobSeekerId == jobSeekerId);
        }
        // 1. Add a new JobSeeker Profile
        public async Task AddProfileAsync(JobSeekerProfile profile)
        {
            profile.Id = Guid.NewGuid();

            await _context.JobSeekerProfiles.AddAsync(profile);
            await _context.SaveChangesAsync();
        }
        // 2. Get a particular profile using JobSeekerId and ProfileId
        public async Task<JobSeekerProfile?> GetJobSeekerProfileByIds(Guid jobseekerId, Guid profileId)
        {
            return await _context.JobSeekerProfiles.FirstOrDefaultAsync(p => p.JobSeekerId == jobseekerId && p.Id == profileId);
        }
        public async Task<JobSeekerProfile?> GetProfileByIdAsync(Guid profileId)
        {
            return await _context.JobSeekerProfiles
                .Include(p => p.JobSeeker)
                    .ThenInclude(js => js.SystemUser)
                        .ThenInclude(su => su.AuthUser)
                .Include(p => p.JobSeekerProfileSkills)
                    .ThenInclude(ps => ps.Skill)
                .Include(p => p.Qualifications)
                .Include(p => p.WorkExperiences)
                .Include(p => p.Resume)
                .FirstOrDefaultAsync(p => p.Id == profileId);
        }
        // 3. Get profile details of a JobSeeker
        public async Task<JobSeekerProfile?> GetProfiledetailAsync(Guid jobseekerId)
        {
            return await _context.JobSeekerProfiles
                 .Include(p => p.JobSeeker)
            .ThenInclude(js => js.SystemUser)
                .ThenInclude(su => su.AuthUser)
                .Where(p => p.JobSeekerId == jobseekerId)
                .Include(p => p.Resume)
                .Include(p => p.JobSeekerProfileSkills)
                    .ThenInclude(ps => ps.Skill)
                .Include(p => p.Qualifications)
                .Include(p => p.WorkExperiences)
                .FirstOrDefaultAsync();
        }
        // 4. Get all profiles belonging to a JobSeeker
        public async Task<List<JobSeekerProfile>> GetProfilesByJobSeekerIdAsync(Guid jobSeekerId)
        {
            return await _context.JobSeekerProfiles
                .Where(p => p.JobSeekerId == jobSeekerId)
                .Include(p => p.Qualifications)
                .Include(p => p.WorkExperiences)
                .Include(p => p.JobSeekerProfileSkills)
                    .ThenInclude(s => s.Skill)
                .Include(p => p.Resume)
                .ToListAsync();
        }
        // 5. Update JobSeeker Profile
        public async Task UpdateJobSeekerProfileAsync(JobSeekerProfile profile)
        {
            var existingProfile = await _context.JobSeekerProfiles.FirstOrDefaultAsync(p => p.Id == profile.Id);

            if (existingProfile == null)
                throw new Exception("JobSeeker profile not found.");

            existingProfile.ProfileName = profile.ProfileName;
            existingProfile.ProfileSummary = profile.ProfileSummary;

            await _context.SaveChangesAsync();
        }

        // 6. Delete JobSeeker Profile
        public async Task DeleteProfileAsync(Guid profileId)
        {
            var profile = await _context.JobSeekerProfiles
                .Include(p => p.JobSeekerProfileSkills)
                .Include(p => p.Qualifications)
                .Include(p => p.WorkExperiences)
                .FirstOrDefaultAsync(p => p.Id == profileId);

            if (profile == null)
                throw new Exception("JobSeeker profile not found.");

            // Remove profile skills (join table records)
            _context.JobSeekerProfileSkills.RemoveRange(
                profile.JobSeekerProfileSkills);

            // Remove qualifications
            _context.Qualifications.RemoveRange(profile.Qualifications);

            // Remove work experiences
            _context.WorkExperiences.RemoveRange(profile.WorkExperiences);

            // Do not delete the Resume here.
            // It may be shared by another profile.

            _context.JobSeekerProfiles.Remove(profile);

            await _context.SaveChangesAsync();
        }
        // =====================================================
        // SKILLS
        // =====================================================
        public async Task<List<Skill>> GetSkillsByIdsAsync(List<Guid> skillIds)
        {
            return await _context.Skills
                .Where(s => skillIds.Contains(s.Id))
                .ToListAsync();
        }
        // 7. Get all available skills
        public async Task<List<Skill>> GetSkillsForProfile()
        {
            return await _context.Skills.OrderBy(s => s.Name).ToListAsync();
        }
        // 8. Add an existing skill to a JobSeeker Profile
        public async Task AddSkillToProfile(Guid profileId, Guid skillId)
        {
            var profileExists = await _context.JobSeekerProfiles.AnyAsync(p => p.Id == profileId);

            if (!profileExists)
                throw new Exception("JobSeeker profile not found.");

            var skillExists = await _context.Skills.AnyAsync(s => s.Id == skillId);

            if (!skillExists)
                throw new Exception("Skill not found.");

            var alreadyAdded = await _context.JobSeekerProfileSkills.AnyAsync(ps => ps.JobSeekerProfileId == profileId && ps.SkillId == skillId);

            if (alreadyAdded)
                throw new Exception("This skill is already added to the profile.");

            var profileSkill = new JobSeekerProfileSkill
            {
                Id = Guid.NewGuid(),
                JobSeekerProfileId = profileId,
                SkillId = skillId
            };

            await _context.JobSeekerProfileSkills.AddAsync(profileSkill);
            await _context.SaveChangesAsync();
        }
        // 9. Remove a skill from a JobSeeker Profile
        public async Task RemoveSkillFromProfile(Guid profileId, Guid skillId)
        {
            var profileSkill = await _context.JobSeekerProfileSkills.FirstOrDefaultAsync(ps => ps.JobSeekerProfileId == profileId && ps.SkillId == skillId);

            if (profileSkill == null)
                throw new Exception("Skill not found in this profile.");

            _context.JobSeekerProfileSkills.Remove(profileSkill);

            await _context.SaveChangesAsync();
        }


        // =====================================================
        // QUALIFICATIONS
        // =====================================================

        // 10. Add a qualification to a profile
        public async Task AddQualificationsToProfile(Guid profileId, Qualification qualification)
        {
            var profileExists = await _context.JobSeekerProfiles.AnyAsync(p => p.Id == profileId);

            if (!profileExists)
                throw new Exception("JobSeeker profile not found.");

            qualification.Id = Guid.NewGuid();
            qualification.JobseekerProfileId = profileId;
            qualification.JobPostId = null;

            await _context.Qualifications.AddAsync(qualification);
            await _context.SaveChangesAsync();
        }

        // 11. Get all qualifications of a profile
        public async Task<List<Qualification>> GetQualification(Guid profileId)
        {
            return await _context.Qualifications.Where(q => q.JobseekerProfileId == profileId).ToListAsync();
        }

        // 12. Update a qualification
        public async Task UpdateQualificationAsync(Qualification qualification)
        {
            var existingQualification = await _context.Qualifications.FirstOrDefaultAsync(q => q.Id == qualification.Id);

            if (existingQualification == null)
                throw new Exception("Qualification not found.");

            existingQualification.Name = qualification.Name;
            existingQualification.Description = qualification.Description;

            await _context.SaveChangesAsync();
        }

        // 13. Delete a qualification belonging to a profile
        public async Task DeleteQualificationAsync(Guid profileId, Guid qualificationId)
        {
            var qualification = await _context.Qualifications.FirstOrDefaultAsync(q => q.Id == qualificationId && q.JobseekerProfileId == profileId);

            if (qualification == null)
                throw new Exception("Qualification not found.");

            _context.Qualifications.Remove(qualification);

            await _context.SaveChangesAsync();
        }

        // =====================================================
        // WORK EXPERIENCES
        // =====================================================

        // 14. Add work experience to a profile
        public async Task AddWorkExperienceToProfile(Guid profileId, WorkExperience workExperience)
        {
            var profileExists = await _context.JobSeekerProfiles.AnyAsync(p => p.Id == profileId);

            if (!profileExists)
                throw new Exception("JobSeeker profile not found.");

            workExperience.Id = Guid.NewGuid();
            workExperience.JobSeekerProfileId = profileId;

            await _context.WorkExperiences.AddAsync(workExperience);
            await _context.SaveChangesAsync();
        }

        // 15. Get all work experiences of a profile
        public async Task<List<WorkExperience>> GetWorkExperiences(Guid profileId)
        {
            return await _context.WorkExperiences.Where(w => w.JobSeekerProfileId == profileId).ToListAsync();
        }

        // 16. Update work experience
        public async Task UpdateWorkExperienceAsync(WorkExperience experience)
        {
            var existingExperience = await _context.WorkExperiences.FirstOrDefaultAsync(w => w.Id == experience.Id);

            if (existingExperience == null)
                throw new Exception("Work experience not found.");

            existingExperience.JobTitle = experience.JobTitle;
            existingExperience.CompanyName = experience.CompanyName;
            existingExperience.Summary = experience.Summary;
            existingExperience.ServiceStart = experience.ServiceStart;
            existingExperience.ServiceEnd = experience.ServiceEnd;

            await _context.SaveChangesAsync();
        }

        // 17. Delete work experience belonging to a profile
        public async Task DeleteWorkExperienceAsync(Guid profileId, Guid experienceId)
        {
            var experience = await _context.WorkExperiences.FirstOrDefaultAsync(w => w.Id == experienceId && w.JobSeekerProfileId == profileId);

            if (experience == null)
                throw new Exception("Work experience not found.");

            _context.WorkExperiences.Remove(experience);

            await _context.SaveChangesAsync();
        }
        // =====================================================
        // RESUME
        // =====================================================

        // 18. Add resume to a profile
        public async Task AddResumeAsync(Guid profileId, Resume resume)
        {
            var profile = await _context.JobSeekerProfiles.FirstOrDefaultAsync(p => p.Id == profileId);

            if (profile == null)
                throw new Exception("JobSeeker profile not found.");

            if (profile.ResumeId != null)
                throw new Exception("A resume is already added to this profile.");

            resume.Id = Guid.NewGuid();

            await _context.Resumes.AddAsync(resume);

            profile.ResumeId = resume.Id;

            await _context.SaveChangesAsync();
        }

        // 19. Get resume using profile ID
        public async Task<Resume?> GetResumeByProfileIdAsync(Guid profileId)
        {
            var profile = await _context.JobSeekerProfiles.Include(p => p.Resume).FirstOrDefaultAsync(p => p.Id == profileId);

            return profile?.Resume;
        }

        // 20. Update resume
        public async Task UpdateResumeAsync(Guid profileId, Resume resume)
        {
            var profile = await _context.JobSeekerProfiles
                .FirstOrDefaultAsync(p => p.Id == profileId);

            if (profile == null)
                throw new Exception("JobSeeker profile not found.");

            if (profile.ResumeId == null)
                throw new Exception("No resume found for this profile.");

            var existingResume = await _context.Resumes.FirstOrDefaultAsync(r => r.Id == profile.ResumeId);

            if (existingResume == null)
                throw new Exception("Resume not found.");

            existingResume.Title = resume.Title;
            existingResume.FileData = resume.FileData;

            await _context.SaveChangesAsync();
        }

        // 21. Delete resume from a profile
        public async Task DeleteResumeAsync(Guid profileId)
        {
            var profile = await _context.JobSeekerProfiles.FirstOrDefaultAsync(p => p.Id == profileId);

            if (profile == null)
                throw new Exception("JobSeeker profile not found.");

            if (profile.ResumeId == null)
                throw new Exception("No resume found for this profile.");

            var resume = await _context.Resumes.FirstOrDefaultAsync(r => r.Id == profile.ResumeId);

            profile.ResumeId = null;

            // Delete resume only if no other profile uses it
            if (resume != null)
            {
                var usedByAnotherProfile = await _context.JobSeekerProfiles.AnyAsync(p => p.ResumeId == resume.Id && p.Id != profileId);

                if (!usedByAnotherProfile)
                    _context.Resumes.Remove(resume);
            }

            await _context.SaveChangesAsync();
        }
      
        
    }
}
