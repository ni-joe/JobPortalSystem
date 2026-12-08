using JobPortalSystem.Controllers;
using JobPortalSystem.Domain.Services.JobPortal.Dto;
using JobPortalSystem.Domain.Services.JobPortal.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobPortalSystem.JPSController.Jobseeker
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class JobSeekerController : BaseApiController<JobSeekerController>
    {
        private readonly IJobSeekerService _service;

        public JobSeekerController(IJobSeekerService service)
        {
            _service = service;
        }

        // =====================================
        // 1. GET ALL JOBS
        // =====================================

        [HttpGet("GetJobs")]
        public async Task<IActionResult> GetJobs()
        {
            var jobs = await _service.GetJobsAsync();
            return Ok(jobs);
        }

        // =====================================
        // 2. SEARCH JOBS
        // =====================================

        [HttpPost("SearchJobs")]
        public async Task<IActionResult> SearchJobs([FromBody] JobSearchDto dto)
        {
            var jobs = await _service.SearchJobsAsync(dto);
            return Ok(jobs);
        }

        // =====================================
        // 3. SAVE JOB
        // =====================================

        [HttpPost("SavedJob/{jobPostId}")]
        public async Task<IActionResult> SavedJob(Guid jobPostId)
        {
            await _service.SavedJobAsync(jobPostId);

            return Ok("Job saved successfully.");
        }

        // =====================================
        // 4. GET SAVED JOBS
        // =====================================

        [HttpGet("GetSavedJob")]
        public async Task<IActionResult> GetSavedJob()
        {
            var savedJobs = await _service.GetSavedJobAsync();
            return Ok(savedJobs);
        }

        // =====================================
        // 5. REMOVE SAVED JOB
        // =====================================

        [HttpDelete("RemoveSavedJob/{jobPostId}")]
        public async Task<IActionResult> RemoveSavedJob(Guid jobPostId)
        {
            await _service.RemoveSavedJobAsync(jobPostId);

            return Ok("Saved job removed successfully.");
        }

        // =====================================
        // 6. SUBMIT APPLICATION
        // =====================================

        [HttpPost("SubmitApplication")]
        public async Task<IActionResult> SubmitApplication([FromBody] ApplyJobRequestDto dto)
        {
            await _service.SubmitApplicationAsync(dto);

            return Ok("Application submitted successfully.");
        }

        // =====================================
        // 7. GET MY APPLICATIONS
        // =====================================

        [HttpGet("GetMyApplications")]
        public async Task<IActionResult> GetMyApplications()
        {
            var applications = await _service.GetMyApplicationsAsync();

            return Ok(applications);
        }

        // =====================================
        // 8. DELETE APPLICATION
        // =====================================

        [HttpDelete("DeleteApplication/{applicationId}")]
        public async Task<IActionResult> DeleteApplication(Guid applicationId)
        {
            await _service.DeleteApplicationAsync(applicationId);

            return Ok("Application deleted successfully.");
        }

        // =====================================
        // 9. GET INTERVIEW SCHEDULE
        // =====================================

        [HttpGet("GetInterviewSchedule")]
        public async Task<IActionResult> GetInterviewSchedule()
        {
            var interviews = await _service.GetInterviewScheduleAsync();

            return Ok(interviews);
        }
    }
}
