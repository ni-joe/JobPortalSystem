using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;

namespace JobPortalSystem.JPSController.Jobprovider
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobProviderCompanyController : ControllerBase
    {
        private readonly IJobProviderCompanyService _companyService;

        public JobProviderCompanyController(IJobProviderCompanyService companyService)
        {
            _companyService = companyService;
        }

        // GET: api/JobProviderCompany
        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobProviderCompanyResponseDto>>> GetAll()
        {
            var companies = await _companyService.GetAllAsync();
            return Ok(companies);
        }

        // GET: api/JobProviderCompany/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<JobProviderCompanyResponseDto>> GetById(Guid id)
        {
            var company = await _companyService.GetByIdAsync(id);
            if (company == null)
            {
                return NotFound($"Company with ID '{id}' was not found.");
            }

            return Ok(company);
        }

        // POST: api/JobProviderCompany
        [HttpPost]
        public async Task<ActionResult<JobProviderCompanyResponseDto>> Create([FromBody] JobProviderCompanyCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _companyService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/JobProviderCompany/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] JobProviderCompanyUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _companyService.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound($"Company with ID '{id}' was not found.");
            }

            return NoContent();
        }

        // DELETE: api/JobProviderCompany/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _companyService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Company with ID '{id}' was not found.");
            }

            return NoContent();
        }

    }
}