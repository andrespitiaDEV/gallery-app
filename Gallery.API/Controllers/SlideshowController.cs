using Gallery.Entities;
using Microsoft.AspNetCore.Mvc;
using Gallery.Business.Services;
using Gallery.Business.Interfaces;

namespace Gallery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SlideshowController : ControllerBase
    {
        private readonly ISlideshowService _service;

        public SlideshowController(ISlideshowService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> Get(Guid userId)
        {
            var duration = await _service.GetDuration(userId);
            return Ok(new { duration });
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SlideshowConfig dto)
        {
            await _service.Save(dto.UserId, dto.ImageDuration);
            return Ok();
        }
    }
}
