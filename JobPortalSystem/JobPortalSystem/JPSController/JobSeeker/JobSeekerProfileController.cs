using JobPortalSystem.Controllers;
using JobPortalSystem.Domain.Services.Profile.DTOs;
using JobPortalSystem.Domain.Services.Profile.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace JobPortalSystem.JPSController.Jobseeker
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class JobSeekerProfileController : BaseApiController<JobSeekerProfileController>
    {
        private readonly IJobSeekerProfileService _service;

        public JobSeekerProfileController(IJobSeekerProfileService service)
        {
            _service = service;
        }

        // 1. ADD PROFILE
        [HttpPost("AddProfile")]
        public async Task<IActionResult> AddProfile([FromBody] ProfileDto dto)
        {
            if (dto == null)
                return BadRequest("Profile data is required.");

            var profile = await _service.CreateProfileAsync(dto);

            return Ok(new
            {
                message = "Profile Added successfully.",
                data = profile
            });
        }

        // =====================================
        // 2. GET PROFILE
        // =====================================

        [HttpGet("GetProfile")]
        public async Task<IActionResult> GetProfile()
        {
            var profile = await _service.GetProfileDetailAsync();

            if (profile == null)
                return NotFound("Profile not found.");

            return Ok(profile);
        }

        //3.UPDATE PROFILE
        [HttpPut("UpdateProfile/{profileId}")]
        public async Task<IActionResult> UpdateProfile(Guid profileId, [FromBody] ProfileDto dto)
        {
            if (dto == null)
                return BadRequest("Profile data is required.");

            var result = await _service.UpdateProfileAsync(profileId, dto);

            return Ok(new
            {
                message = "Profile updated successfully.",
                data = result
            });
        }

        // 4. DELETE PROFILE
        [HttpDelete("DeleteProfile/{profileId}")]
        public async Task<IActionResult> DeleteProfile(Guid profileId)
        {
            await _service.DeleteProfileAsync(profileId);

            return Ok(new
            {
                message = "Profile Deleted successfully."
            });
        }

        //// 5. UPLOAD RESUME
        //[HttpPost("resume")]
        //public async Task<IActionResult> UploadResume(
        //    [FromForm] IFormFile file)
        //{
        //    await _service.UploadResumeAsync(file);

        //    return Ok(new
        //    {
        //        message = "Resume uploaded successfully."
        //    });
        //}

        // 6. GET QUALIFICATION
        [HttpGet("Get Qualification/{profileId}")]
        public async Task<IActionResult> GetQualification(Guid profileId)
        {
            var qualifications =
                await _service.GetQualificationsAsync(profileId);

            return Ok(qualifications);
        }

        // 7. ADD QUALIFICATION
        [HttpPost("Add Qualification/{profileId}")]
        public async Task<IActionResult> AddQualification(
      Guid profileId,
      [FromBody] QualificationDto dto)
        {
            await _service.AddQualificationAsync(profileId, dto);

            return Ok(new
            {
                message = "Qualification Added successfully."
            });
        }

        // 8. GET SKILL
        [HttpGet("Get Skill")]
        public async Task<IActionResult> GetSkill()
        {
            var skills = await _service.GetAvailableSkillsAsync();

            return Ok(skills);
        }

        // 9. ADD SKILL

        [HttpPost("Add Skill/{profileId}/{skillId}")]
        public async Task<IActionResult> AddSkill(
            Guid profileId, Guid skillId)
        {
            await _service.AddSkillToMyProfileAsync(
                profileId, skillId);

            return Ok(new
            {
                message = "Skill Added successfully."
            });
        }


        // 10. ADD EXPERIENCE
        [HttpPost("Add Experience/{profileId}")]
        public async Task<IActionResult> AddExperience(
        Guid profileId,
        [FromBody] WorkExperienceDto dto)
        {
            await _service.AddWorkExperienceAsync(profileId, dto);

            return Ok(new
            {
                message = "Experience Added successfully."
            });
        }
    }
}
