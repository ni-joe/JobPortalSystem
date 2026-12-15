using JobPortalSystem.Domain.Services.JobProvider.DTOs;
using JobPortalSystem.Domain.Services.JobProvider.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobPortalSystem.Controllers.JobProvider
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyUserController : ControllerBase
    {
        private readonly ICompanyUserService _companyUserService;

        public CompanyUserController(ICompanyUserService companyUserService)
        {
            _companyUserService = companyUserService;
        }

        // GET: api/CompanyUser
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompanyUserResponseDto>>> GetAll()
        {
            var users = await _companyUserService.GetAllAsync();
            return Ok(users);
        }

        // GET: api/CompanyUser/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CompanyUserResponseDto>> GetById(Guid id)
        {
            var user = await _companyUserService.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound($"Company user with ID '{id}' was not found.");
            }

            return Ok(user);
        }

        // POST: api/CompanyUser
        [HttpPost]
        public async Task<ActionResult<CompanyUserResponseDto>> Create([FromBody] CompanyUserCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _companyUserService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/CompanyUser/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CompanyUserUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _companyUserService.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound($"Company user with ID '{id}' was not found.");
            }

            return NoContent();
        }

        // DELETE: api/CompanyUser/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _companyUserService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Company user with ID '{id}' was not found.");
            }

            return NoContent();
        }
    }
}
