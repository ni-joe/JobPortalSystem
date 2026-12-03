using JobPortalSystem.Domain.Services.JobPortal.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobPortalSystem.Domain.Services.JobPortal.Interfaces
{
 public interface IJobSeekerService
    {
        // JOB SEARCH
        Task<List<JobDetailsDto>> GetJobsAsync();
        Task<List<JobDetailsDto>> SearchJobsAsync(JobSearchDto dto);

        // SAVED JOB
        Task SavedJobAsync(Guid jobPostId);
        Task<List<SavedJobDto>> GetSavedJobAsync();
        Task RemoveSavedJobAsync(Guid jobPostId);

        // JOB APPLICATION
        Task SubmitApplicationAsync(ApplyJobRequestDto dto);
        Task<List<JobApplicationDto>> GetMyApplicationsAsync();
        Task DeleteApplicationAsync(Guid applicationId);

        // INTERVIEW
        Task<List<InterviewScheduleDto>> GetInterviewScheduleAsync();
    }
}
