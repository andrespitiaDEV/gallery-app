using Microsoft.AspNetCore.Mvc;
using Gallery.Business.DTOs;
using Gallery.Business.Services;
using Gallery.Business.Interfaces;

namespace Gallery.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            await _service.Register(dto);
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _service.Login(dto);

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Email
            });
        }
    }
}
