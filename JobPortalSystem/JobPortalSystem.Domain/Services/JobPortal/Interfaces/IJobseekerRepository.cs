using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.JobPortal.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobPortal.Interfaces
{
  public interface IJobseekerRepository
    {
        // JOB SEARCH
        Task<List<JobPost>> GetJobsAsync();
        Task<List<JobPost>> SearchJobsAsync(JobSearchDto dto);
        Task<JobPost?> GetJobByIdAsync(Guid jobPostId);

        // SAVED JOB
        Task AddSavedJobAsync(SavedJob savedJob);
        Task<List<SavedJob>> GetSavedJobsAsync(Guid jobSeekerId);
        Task<SavedJob?> GetSavedJobAsync(Guid jobSeekerId, Guid jobPostId);

        Task DeleteSavedJobAsync(SavedJob savedJob);

        // JOB APPLICATION
        Task AddApplicationAsync(JobApplication application);
        Task<List<JobApplication>> GetMyApplicationsAsync(Guid jobSeekerId);
        Task<JobApplication?> GetExistingApplicationAsync(Guid jobSeekerId, Guid jobPostId);
        Task<JobApplication?> GetApplicationByIdAsync(Guid applicationId, Guid jobSeekerId);
        Task DeleteApplicationAsync(JobApplication application);

        Task<Guid?> GetJobSeekerIdByUserIdAsync(Guid userId);

        // INTERVIEW
        Task<List<Interview>> GetInterviewScheduleAsync(Guid jobSeekerId);
    }

}
