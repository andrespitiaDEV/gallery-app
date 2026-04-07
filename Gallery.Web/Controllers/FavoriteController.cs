using Gallery.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Gallery.Web.Controllers
{ 
    public class FavoriteController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public FavoriteController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] FavoriteRequest model)
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var request = new
            {
                UserId = Guid.Parse(userId),
                ContentId = model.ContentId
            };

            var client = _httpClientFactory.CreateClient("api");

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/favorite", content);

            if (!response.IsSuccessStatusCode)
                return BadRequest();

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Toggle([FromBody] FavoriteRequest request)
        {
            var userId = HttpContext.Session.GetString("UserId");

            var client = _httpClientFactory.CreateClient("api");

            var json = JsonSerializer.Serialize(new
            {
                userId = Guid.Parse(userId),
                contentId = request.ContentId
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/favorite/toggle", content);

            var responseJson = await response.Content.ReadAsStringAsync();

            return Content(responseJson, "application/json");
        }
    }
}
