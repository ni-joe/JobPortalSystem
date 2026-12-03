using JobPortalSystem.Controllers;
using JobPortalSystem.Domain.Services.Authuser.Interfaces;
using JobPortalSystem.Domain.Services.Login.DTOs;
using JobPortalSystem.Domain.Services.Login.Interfaces;
using JobPortalSystem.Domain.Services.SignUp.DTOs;
using JobPortalSystem.Domain.Services.SignUp.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobPortalSystem.JPSController
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseApiController<UserController>
    {
        private readonly ISignUpService _signupService;
        private readonly ILogin1Service _loginService;
        private readonly IAuthuserService _authuserService;

        public UserController(ISignUpService signupService, ILogin1Service loginService, IAuthuserService authuserService)
        {
            _signupService = signupService;
            _loginService = loginService;
            _authuserService = authuserService;
        }

        // 1. REGISTER 
        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _signupService.RegisterAsync(dto);

            return Ok(new
            {
                message = result
            });
        }

        // 2. VERIFY EMAIL
        [HttpPost("VerifyEmail")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyEmail(VerifyEmailDto dto)
        {
            var result = await _signupService.VerifyEmailAsync(dto);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Email verification failed"
                });
            }

            return Ok(new
            {
                message = "Email verified successfully"
            });
        }

        // 3. SET PASSWORD
        [HttpPost("SetPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> SetPassword(SetPasswordDto dto)
        {
            var result = await _signupService.SetPasswordAsync(dto);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Password setup failed"
                });
            }

            return Ok(new
            {
                message = "Password set successfully"
            });
        }

        // 4. LOGIN 
        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginJobSeeker(LoginDto dto)
        {
            var result = await _loginService.LoginAsync(dto);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password"
                });
            }

            return Ok(result);
        }

        //// 5. GET LOGGED-IN USER ID
        //[HttpGet("GetUserId")]
        //[Authorize(Roles = "JOB_SEEKER")]
        //public IActionResult GetUserId()
        //{
        //    var userId = _authuserService.GetUserId();

        //    return Ok(new
        //    {
        //        UserId = userId
        //    });
        //}
    }
}
