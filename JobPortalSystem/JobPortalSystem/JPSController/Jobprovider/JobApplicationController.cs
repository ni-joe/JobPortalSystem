using JobPortalSystem.Domain.Services.JobProvider.DTOs.JobApplication;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobPortalSystem.JPSController.Jobprovider
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobApplicationController : ControllerBase
    {
        private readonly IJobApplicationService _jobApplicationService;

        public JobApplicationController(IJobApplicationService jobApplicationService)
        {
            _jobApplicationService = jobApplicationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobApplicationResponseDto>>> GetAll()
        {
            var applications = await _jobApplicationService.GetAllAsync();
            return Ok(applications);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<JobApplicationResponseDto>> GetById(Guid id)
        {
            var application = await _jobApplicationService.GetByIdAsync(id);
            if (application == null)
            {
                return NotFound();
            }

            return Ok(application);
        }

        // Matches API Listing: GET api/JobApplication/job/{jobId}
        [HttpGet("job/{jobId:guid}")]
        public async Task<ActionResult<IEnumerable<JobApplicationResponseDto>>> GetByJobId(Guid jobId)
        {
            var applications = await _jobApplicationService.GetByJobIdAsync(jobId);
            return Ok(applications);
        }

        [HttpPost]
        public async Task<ActionResult<JobApplicationResponseDto>> Create([FromBody] JobApplicationCreateDto dto)
        {
            var created = await _jobApplicationService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // Matches API Listing: PUT api/JobApplication/{id}/status
        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] JobApplicationStatusUpdateDto dto)
        {
            var updated = await _jobApplicationService.UpdateStatusAsync(id, dto);
            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _jobApplicationService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
