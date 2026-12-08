using AutoMapper;
using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.Authuser.Interfaces;
using JobPortalSystem.Domain.Services.Profile.DTOs;
using JobPortalSystem.Domain.Services.SignUp.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace JobPortalSystem.Domain.Services.Profile.Interfaces
{
    public class JobSeekerProfileService : IJobSeekerProfileService
    {
        private readonly IJobSeekerProfileRepository _repository;
        private readonly IMapper _mapper;
        private readonly IAuthuserService _authUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ISignupRepository _signuprepository;

        public JobSeekerProfileService(IJobSeekerProfileRepository repository, IMapper mapper, IAuthuserService authUserService, IHttpContextAccessor httpContextAccessor, ISignupRepository signupRepository)
        {
            _repository = repository;
            _mapper = mapper;
            _authUserService = authUserService;
            _httpContextAccessor = httpContextAccessor;
            _signuprepository = signupRepository;
        }

        private async Task<Guid> GetCurrentJobSeekerIdAsync()
        {
            var claims = _httpContextAccessor.HttpContext?
        .User.Claims.ToList();

            foreach (var claim in claims ?? new List<Claim>())
            {
                Console.WriteLine($"Claim Type: {claim.Type}");
                Console.WriteLine($"Claim Value: {claim.Value}");
            }

            var userIdClaim = claims?
                .FirstOrDefault(c => c.Type == "UserId")?.Value;

            if (!Guid.TryParse(userIdClaim, out Guid userId))
            {
                throw new Exception(
                    $"Invalid User ID: {userIdClaim ?? "Claim not found"}");
            }

            var jobSeekerId = await _signuprepository
                .GetJobSeekerIdByUserIdAsync(userId);

            if (jobSeekerId == null)
            {
                throw new Exception("JobSeeker not found.");
            }

            return jobSeekerId.Value;

        }

        // ========== JOBSEEKER PROFILE ==========

        public async Task<JobSeekerProfileDto> CreateProfileAsync(ProfileDto dto)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            // Get skill details from database
            var skills = await _repository.GetSkillsByIdsAsync(dto.SkillIds.Distinct().ToList());

            var profile = new JobSeekerProfile
            {
                Id = Guid.NewGuid(),
                JobSeekerId = jobSeekerId,
                ProfileName = dto.ProfileName,
                ProfileSummary = dto.ProfileSummary,

                Qualifications = dto.Qualifications.Select(q => new Qualification
                {
                    Id = Guid.NewGuid(),
                    Name = q.Name,
                    Description = q.Description,
                    JobPostId = null
                }).ToList(),

                WorkExperiences = dto.WorkExperiences.Select(w => new WorkExperience
                {
                    Id = Guid.NewGuid(),
                    JobTitle = w.JobTitle,
                    CompanyName = w.CompanyName,
                    Summary = w.Summary,
                    ServiceStart = w.ServiceStart,
                    ServiceEnd = w.ServiceEnd
                }).ToList(),

                JobSeekerProfileSkills = skills.Select(s =>
                    new JobSeekerProfileSkill
                    {
                        Id = Guid.NewGuid(),
                        SkillId = s.Id,
                        Skill = s
                    }).ToList()
            };

            // Set ProfileId for related records
            foreach (var q in profile.Qualifications)
                q.JobseekerProfileId = profile.Id;

            foreach (var w in profile.WorkExperiences)
                w.JobSeekerProfileId = profile.Id;

            foreach (var s in profile.JobSeekerProfileSkills)
                s.JobSeekerProfileId = profile.Id;

            // Save profile
            await _repository.AddProfileAsync(profile);

            // Fetch saved profile with related data
            var savedProfile = await _repository.GetProfileByIdAsync(profile.Id);

            if (savedProfile == null)
                throw new Exception("Profile not found after saving.");

            // Map to response DTO
            return _mapper.Map<JobSeekerProfileDto>(savedProfile);
        }

        public async Task<JobSeekerProfileDto?> GetProfileDetailAsync()
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetProfiledetailAsync(jobSeekerId);

            if (profile == null)
                return null;

            return _mapper.Map<JobSeekerProfileDto>(profile);
        }

        public async Task<List<JobSeekerProfileDto>> GetMyProfilesAsync()
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profiles = await _repository.GetProfilesByJobSeekerIdAsync(jobSeekerId);

            return _mapper.Map<List<JobSeekerProfileDto>>(profiles);
        }

        public async Task<JobSeekerProfileDto> UpdateProfileAsync(Guid profileId, ProfileDto dto)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            // Get existing profile with related data
            var profile = await _repository.GetJobSeekerProfileByIds(jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            // 1. Update basic profile details
            profile.ProfileName = dto.ProfileName;
            profile.ProfileSummary = dto.ProfileSummary;


            // 2. Update Qualifications

            var qualificationIds = dto.Qualifications
                .Where(q => q.Id != Guid.Empty)
                .Select(q => q.Id)
                .ToList();

            // Remove qualifications not included in request
            var removedQualifications = profile.Qualifications
                .Where(q => !qualificationIds.Contains(q.Id))
                .ToList();

            foreach (var q in removedQualifications)
            {
                profile.Qualifications.Remove(q);
            }

            foreach (var q in dto.Qualifications)
            {
                if (q.Id != Guid.Empty)
                {
                    // Existing qualification: update
                    var existingQualification = profile.Qualifications
                        .FirstOrDefault(x => x.Id == q.Id);

                    if (existingQualification == null)
                        throw new Exception("Invalid qualification ID.");

                    existingQualification.Name = q.Name;
                    existingQualification.Description = q.Description;
                }
                else
                {
                    // New qualification: add
                    profile.Qualifications.Add(new Qualification
                    {
                        Id = Guid.NewGuid(),
                        JobseekerProfileId = profile.Id,
                        Name = q.Name,
                        Description = q.Description,
                        JobPostId = null
                    });
                }
            }


            // 3. Update Work Experiences

            var experienceIds = dto.WorkExperiences
                .Where(w => w.Id.HasValue)
                .Select(w => w.Id!.Value)
                .ToList();

            // Remove experiences not included in request
            var removedExperiences = profile.WorkExperiences.Where(w => !experienceIds.Contains(w.Id)).ToList();

            foreach (var experience in removedExperiences)
            {
                profile.WorkExperiences.Remove(experience);
            }

            foreach (var w in dto.WorkExperiences)
            {
                if (w.Id.HasValue)
                {
                    // Existing experience: update
                    var existingExperience = profile.WorkExperiences
                        .FirstOrDefault(x => x.Id == w.Id.Value);

                    if (existingExperience == null)
                        throw new Exception("Invalid work experience ID.");

                    existingExperience.JobTitle = w.JobTitle;
                    existingExperience.CompanyName = w.CompanyName;
                    existingExperience.Summary = w.Summary;
                    existingExperience.ServiceStart = w.ServiceStart;
                    existingExperience.ServiceEnd = w.ServiceEnd;
                }
                else
                {
                    // New experience: add
                    profile.WorkExperiences.Add(new WorkExperience
                    {
                        Id = Guid.NewGuid(),
                        JobSeekerProfileId = profile.Id,
                        JobTitle = w.JobTitle,
                        CompanyName = w.CompanyName,
                        Summary = w.Summary,
                        ServiceStart = w.ServiceStart,
                        ServiceEnd = w.ServiceEnd
                    });
                }
            }


            // 4. Update Skills

            var distinctSkillIds = dto.SkillIds.Distinct().ToList();

            var skills = await _repository.GetSkillsByIdsAsync(distinctSkillIds);

            if (skills.Count != distinctSkillIds.Count)
                throw new Exception("One or more selected skills are invalid.");

            profile.JobSeekerProfileSkills.Clear();

            foreach (var skill in skills)
            {
                profile.JobSeekerProfileSkills.Add(new JobSeekerProfileSkill
                {
                    Id = Guid.NewGuid(),
                    JobSeekerProfileId = profile.Id,
                    SkillId = skill.Id,
                    Skill = skill
                });
            }


            // 5. Save changes
            await _repository.UpdateJobSeekerProfileAsync(profile);

            // 6. Return updated profile
            return _mapper.Map<JobSeekerProfileDto>(profile);
        }

        public async Task DeleteProfileAsync(Guid profileId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            await _repository.DeleteProfileAsync(profileId);
        }

        // ========== SKILLS ==========

        public async Task<List<SkillDto>> GetAvailableSkillsAsync()
        {
            var skills = await _repository.GetSkillsForProfile();

            return _mapper.Map<List<SkillDto>>(skills);
        }

        public async Task AddSkillToMyProfileAsync(Guid profileId, Guid skillId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            await _repository.AddSkillToProfile(profileId, skillId);
        }

        public async Task RemoveSkillFromMyProfileAsync(Guid profileId, Guid skillId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            await _repository.RemoveSkillFromProfile(profileId, skillId);
        }

        // ========== QUALIFICATIONS ==========

        public async Task AddQualificationAsync(Guid profileId, QualificationDto qualification)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            var newQualification = _mapper.Map<Qualification>(qualification);

            newQualification.Id = Guid.NewGuid();
            newQualification.JobseekerProfileId = profileId;
            newQualification.JobPostId = null;

            await _repository.AddQualificationsToProfile(profileId, newQualification);
        }

        public async Task<List<QualificationDto>> GetQualificationsAsync(Guid profileId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            var qualifications = await _repository.GetQualification(profileId);

            return _mapper.Map<List<QualificationDto>>(qualifications);
        }

        public async Task UpdateQualificationAsync(Guid profileId, Guid qualificationId, QualificationDto qualification)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            var qualifications = await _repository.GetQualification(profileId);

            var existing = qualifications.FirstOrDefault(q => q.Id == qualificationId);

            if (existing == null)
                throw new Exception("Qualification not found.");

            _mapper.Map(qualification, existing);

            await _repository.UpdateQualificationAsync(existing);
        }

        public async Task DeleteQualificationAsync(
            Guid profileId, Guid qualificationId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(
                jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            await _repository.DeleteQualificationAsync(
                profileId, qualificationId);
        }

        // ========== WORK EXPERIENCES ==========

        public async Task AddWorkExperienceAsync(
            Guid profileId, WorkExperienceDto experience)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(
                jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            var workExperience =
                _mapper.Map<WorkExperience>(experience);

            workExperience.Id = Guid.NewGuid();
            workExperience.JobSeekerProfileId = profileId;

            await _repository.AddWorkExperienceToProfile(
                profileId, workExperience);
        }

        public async Task<List<WorkExperienceDto>> GetWorkExperiencesAsync(
            Guid profileId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(
                jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            var experiences =
                await _repository.GetWorkExperiences(profileId);

            return _mapper.Map<List<WorkExperienceDto>>(experiences);
        }

        public async Task UpdateWorkExperienceAsync(
            Guid profileId,
            Guid experienceId,
            WorkExperienceDto experience)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(
                jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            var experiences =
                await _repository.GetWorkExperiences(profileId);

            var existing = experiences
                .FirstOrDefault(e => e.Id == experienceId);

            if (existing == null)
                throw new Exception("Work experience not found.");

            _mapper.Map(experience, existing);

            await _repository.UpdateWorkExperienceAsync(existing);
        }

        public async Task DeleteWorkExperienceAsync(
            Guid profileId, Guid experienceId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(
                jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            await _repository.DeleteWorkExperienceAsync(
                profileId, experienceId);
        }

        // ========== RESUME ==========

        public async Task AddResumeAsync(
            Guid profileId, ResumeDto resume)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(
                jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            if (profile.ResumeId != null)
                throw new Exception("Resume already exists. Use update.");

            var newResume = _mapper.Map<Resume>(resume);
            newResume.Id = Guid.NewGuid();

            await _repository.AddResumeAsync(profileId, newResume);
        }

        public async Task<ResumeResponseDto?> GetResumeAsync(Guid profileId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(
                jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            var resume =
                await _repository.GetResumeByProfileIdAsync(profileId);

            if (resume == null)
                return null;

            return _mapper.Map<ResumeResponseDto>(resume);
        }

        public async Task UpdateResumeAsync(
            Guid profileId, ResumeDto resume)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(
                jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            var existingResume =
                await _repository.GetResumeByProfileIdAsync(profileId);

            if (existingResume == null)
                throw new Exception("Resume not found.");

            _mapper.Map(resume, existingResume);

            await _repository.UpdateResumeAsync(profileId, existingResume);
        }

        public async Task DeleteResumeAsync(Guid profileId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var profile = await _repository.GetJobSeekerProfileByIds(
                jobSeekerId, profileId);

            if (profile == null)
                throw new Exception("Profile not found.");

            await _repository.DeleteResumeAsync(profileId);
        }
        public async Task<ResumeResponseDto> UploadResumeAsync(UploadResumeDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                throw new Exception("Please select a resume file.");

            // Check file extension
            var extension = Path.GetExtension(dto.File.FileName)
                .ToLowerInvariant();

            var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };

            if (!allowedExtensions.Contains(extension))
                throw new Exception("Only PDF, DOC and DOCX files are allowed.");

            // Maximum file size: 5 MB
            if (dto.File.Length > 5 * 1024 * 1024)
                throw new Exception("File size must not exceed 5 MB.");

            // Get current JobSeekerId
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            // Get profile
            var profile = await _repository
                .GetProfileByJobSeekerIdAsync(jobSeekerId);

            if (profile == null)
                throw new Exception("JobSeeker profile not found.");

            // Convert file into byte array
            using var memoryStream = new MemoryStream();

            await dto.File.CopyToAsync(memoryStream);

            // Create Resume
            var resume = new Resume
            {
                Title = dto.Title,
                FileData = memoryStream.ToArray()
            };

            // Save using existing repository method
            await _repository.AddResumeAsync(profile.Id, resume);

            return new ResumeResponseDto
            {
                Id = resume.Id,
                Title = resume.Title
            };
        }
    }
}
