using Microsoft.AspNetCore.Mvc;
using Semester2class3.DTO.Request;
using Semester2class3.Implementation.Interface;

namespace Semester2class3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthInterface _authService; // injected via constructor

        public AuthController(IAuthInterface authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserDto userDto)
        {
            var response = await _authService.RegisterUserAsync(userDto); // instance call, correct arg
            return response.Success ? Ok(response) : BadRequest(response); // removed duplicate if block
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto) // lowercase instance param
        {
            var loginResponse = await _authService.LoginUserAsync(loginDto); // pass instance not type
            return loginResponse.Success ? Ok(loginResponse) : Unauthorized(loginResponse);
        }
    }
}