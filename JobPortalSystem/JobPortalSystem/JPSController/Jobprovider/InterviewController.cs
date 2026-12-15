using JobPortalSystem.Domain.Services.JobProvider.DTOs.Interview;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobPortalSystem.JPSController.Jobprovider
{
    [Route("api")]
    [ApiController]
    public class InterviewController : ControllerBase
    {
        private readonly IInterviewService _interviewService;

        public InterviewController(IInterviewService interviewService)
        {
            _interviewService = interviewService;
        }

        [HttpGet("InterviewSchedule")]
        public async Task<ActionResult<IEnumerable<InterviewResponseDto>>> GetAll()
        {
            var interviews = await _interviewService.GetAllAsync();
            return Ok(interviews);
        }

        [HttpGet("InterviewSchedule/{id:guid}")]
        public async Task<ActionResult<InterviewResponseDto>> GetById(Guid id)
        {
            var interview = await _interviewService.GetByIdAsync(id);
            if (interview == null)
            {
                return NotFound();
            }

            return Ok(interview);
        }

        // Matches API Listing: GET company/company-user/{companyid}/Interviewlist
        [HttpGet("company/company-user/{companyid:guid}/Interviewlist")]
        public async Task<ActionResult<IEnumerable<InterviewResponseDto>>> GetInterviewList(Guid companyid)
        {
            var interviews = await _interviewService.GetByCompanyUserAsync(companyid);
            return Ok(interviews);
        }

        // Matches API Listing: POST InterviewSchedule
        [HttpPost("InterviewSchedule")]
        public async Task<ActionResult<InterviewResponseDto>> ScheduleInterview([FromBody] InterviewScheduleCreateDto dto)
        {
            var created = await _interviewService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpDelete("InterviewSchedule/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _interviewService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
