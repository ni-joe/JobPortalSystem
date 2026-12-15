using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;

namespace JobPortalSystem.JPSController.Jobprovider
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobPostController : ControllerBase
    {
        private readonly IJobPostService _jobPostService;

        public JobPostController(IJobPostService jobPostService)
        {
            _jobPostService = jobPostService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobPostResponseDto>>> GetAll()
        {
            var jobPosts = await _jobPostService.GetAllAsync();
            return Ok(jobPosts);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<JobPostResponseDto>> GetById(Guid id)
        {
            var jobPost = await _jobPostService.GetByIdAsync(id);
            if (jobPost == null)
            {
                return NotFound($"Job post with ID '{id}' was not found.");
            }

            return Ok(jobPost);
        }

        [HttpPost]
        public async Task<ActionResult<JobPostResponseDto>> Create([FromBody] JobPostCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdJobPost = await _jobPostService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdJobPost.Id }, createdJobPost);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] JobPostUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _jobPostService.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound($"Job post with ID '{id}' was not found.");
            }

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _jobPostService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Job post with ID '{id}' was not found.");
            }

            return NoContent();
        }
    }
}
