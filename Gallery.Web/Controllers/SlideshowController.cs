using Gallery.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Gallery.Web.Controllers
{
    public class SlideshowController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SlideshowController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(Guid? categoryId)
        {
            var client = _httpClientFactory.CreateClient("api");

            var catResponse = await client.GetAsync("api/category");
            var catJson = await catResponse.Content.ReadAsStringAsync();

            var categories = JsonSerializer.Deserialize<List<CategoryViewModel>>(catJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var selectedId = categoryId ?? categories.First().Id;

            var contentResponse = await client.GetAsync($"api/content?categoryId={selectedId}&page=1&size=50");
            var contentJson = await contentResponse.Content.ReadAsStringAsync();

            var content = JsonSerializer.Deserialize<List<ContentViewModel>>(contentJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            ViewBag.Categories = categories;
            ViewBag.Selected = selectedId;

            return View(content);
        }

        public async Task<IActionResult> Favorites()
        {
            var userId = HttpContext.Session.GetString("UserId");

            var client = _httpClientFactory.CreateClient("api");

            // favoritos
            var favRes = await client.GetAsync($"api/favorite/{userId}");
            var favJson = await favRes.Content.ReadAsStringAsync();

            var items = JsonSerializer.Deserialize<List<ContentViewModel>>(favJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // duración
            var configRes = await client.GetAsync($"api/slideshow/{userId}");
            var configJson = await configRes.Content.ReadAsStringAsync();

            int duration = 3;

            if (!string.IsNullOrEmpty(configJson))
            {
                var jsonDoc = JsonDocument.Parse(configJson);

                if (jsonDoc.RootElement.TryGetProperty("duration", out var durationElement))
                {
                    duration = durationElement.GetInt32();
                }
            }
            ViewBag.Duration = duration;

            return View(items);
        }

        [HttpPost]
        public async Task<IActionResult> SaveConfig(int duration)
        {
            var userId = HttpContext.Session.GetString("UserId");

            var client = _httpClientFactory.CreateClient("api");

            var json = JsonSerializer.Serialize(new
            {
                userId = Guid.Parse(userId),
                imageDuration = duration
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PostAsync("api/slideshow", content);

            return RedirectToAction("Favorites");
        }
    }
}
