using Microsoft.AspNetCore.Mvc;
using Gallery.Business.Interfaces;
using Gallery.Business.DTOs;

namespace Gallery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoriteController : ControllerBase
    {
        private readonly IFavoriteService _service;

        public FavoriteController(IFavoriteService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> Get(Guid userId)
        {
            var data = await _service.GetByUser(userId);
            return Ok(data);
        }

        [HttpPost("toggle")]
        public async Task<IActionResult> Toggle([FromBody] CreateFavoriteDto dto)
        {
            var result = await _service.Toggle(dto);
            return Ok(new { isFavorite = result });
        }
    }
}