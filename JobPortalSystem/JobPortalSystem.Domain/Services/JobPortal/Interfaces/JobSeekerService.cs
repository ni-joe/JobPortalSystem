using AutoMapper;

using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.Authuser.Interfaces;
using JobPortalSystem.Domain.Services.JobPortal.Dto;
using JobPortalSystem.Domain.Services.JobPortal.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobSeeker.Interfaces
{
 public class JobSeekerService:IJobSeekerService
    {
        private readonly IJobseekerRepository _repository;
        private readonly IMapper _mapper;
        private readonly IAuthuserService _authuserService;

        public JobSeekerService(IJobseekerRepository repository, IMapper mapper, IAuthuserService authuserService)
        {
            _repository = repository;
            _mapper = mapper;
            _authuserService = authuserService;
        }

        // ==========================================
        // GET LOGGED-IN JOBSEEKER ID
        // ==========================================

        private async Task<Guid> GetCurrentJobSeekerIdAsync()
        {
            var userIdString = _authuserService.GetUserId();

            Console.WriteLine("User ID from JWT: " + userIdString);

            if (!Guid.TryParse(userIdString, out Guid userId))
            {
                throw new Exception(
                    $"Invalid User ID from JWT: '{userIdString}'");
            }

            var jobSeekerId = await _repository
                .GetJobSeekerIdByUserIdAsync(userId);

            if (jobSeekerId == null)
            {
                throw new Exception("JobSeeker not found.");
            }

            return jobSeekerId.Value;
        }
        // ==========================================
        // JOB SEARCH
        // ==========================================

        public async Task<List<JobDetailsDto>> GetJobsAsync()
        {
            var jobs = await _repository.GetJobsAsync();

            return _mapper.Map<List<JobDetailsDto>>(jobs);
        }

        public async Task<List<JobDetailsDto>> SearchJobsAsync(
            JobSearchDto dto)
        {
            var jobs = await _repository.SearchJobsAsync(dto);

            return _mapper.Map<List<JobDetailsDto>>(jobs);
        }


        // ==========================================
        // SAVED JOB
        // ==========================================

        public async Task SavedJobAsync(Guid jobPostId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var job = await _repository.GetJobByIdAsync(jobPostId);

            if (job == null)
            {
                throw new Exception("Job not found.");
            }

            var existing = await _repository.GetSavedJobAsync(jobSeekerId, jobPostId);

            if (existing != null)
            {
                throw new Exception("Job already saved.");
            }

            var savedJob = new SavedJob
            {
                Id = Guid.NewGuid(),
                Job = jobPostId,
                SavedBy = jobSeekerId,
                DateSaved = DateTime.UtcNow
            };

            await _repository.AddSavedJobAsync(savedJob);
        }

        public async Task<List<SavedJobDto>> GetSavedJobAsync()
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var savedJobs =
                await _repository.GetSavedJobsAsync(jobSeekerId);

            return _mapper.Map<List<SavedJobDto>>(savedJobs);
        }

        public async Task RemoveSavedJobAsync(Guid jobPostId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var savedJob = await _repository.GetSavedJobAsync(jobSeekerId, jobPostId);

            if (savedJob == null)
            {
                throw new Exception("Saved job not found.");
            }

            await _repository.DeleteSavedJobAsync(savedJob);
        }


        // ==========================================
        // JOB APPLICATION
        // ==========================================

        public async Task SubmitApplicationAsync(ApplyJobRequestDto dto)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            // Check job exists
            var job = await _repository.GetJobByIdAsync(dto.JobPostId);

            if (job == null)
            {
                throw new Exception("Job not found.");
            }

            // Check already applied
            var existing = await _repository.GetExistingApplicationAsync(jobSeekerId, dto.JobPostId);

            if (existing != null)
            {
                throw new Exception("Already applied for this job.");
            }

            //// Check resume belongs to this JobSeeker
            //var validResume =
            //    await _repository.IsResumeBelongsToJobSeekerAsync(
            //        jobSeekerId, dto.ResumeId);

            //if (!validResume)
            //{
            //    throw new Exception("Invalid resume.");
            //}

            var application = new JobApplication
            {
                Id = Guid.NewGuid(),
                JobPostId = dto.JobPostId,
                Applicant = jobSeekerId,
                ResumeId = dto.ResumeId,
                CoverLetter = dto.CoverLetter,
                DateSubmitted = DateTime.UtcNow,
                Status = Enums.Status.PENDING
            };

            await _repository.AddApplicationAsync(application);
        }

        public async Task<List<JobApplicationDto>> GetMyApplicationsAsync()
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var applications = await _repository.GetMyApplicationsAsync(jobSeekerId);

            return _mapper.Map<List<JobApplicationDto>>(applications);
        }

        public async Task DeleteApplicationAsync(Guid applicationId)
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var application = await _repository.GetApplicationByIdAsync(applicationId, jobSeekerId);

            if (application == null)
            {
                throw new Exception("Application not found.");
            }

            await _repository.DeleteApplicationAsync(application);
        }


        // ==========================================
        // INTERVIEW SCHEDULE
        // ==========================================

        public async Task<List<InterviewScheduleDto>>
            GetInterviewScheduleAsync()
        {
            var jobSeekerId = await GetCurrentJobSeekerIdAsync();

            var interviews =
                await _repository.GetInterviewScheduleAsync(jobSeekerId);

            return _mapper.Map<List<InterviewScheduleDto>>(interviews);
        }
    }
}
