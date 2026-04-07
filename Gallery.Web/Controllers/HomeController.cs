using Gallery.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace Gallery.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(Guid? categoryId)
        {
            var client = _httpClientFactory.CreateClient("api");

            var catRes = await client.GetAsync("api/category");
            var catJson = await catRes.Content.ReadAsStringAsync();

            var categories = JsonSerializer.Deserialize<List<CategoryViewModel>>(catJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var selectedId = categoryId ?? categories.First().Id;

            var contentRes = await client.GetAsync($"api/content?categoryId={selectedId}&page=1&size=50");
            var contentJson = await contentRes.Content.ReadAsStringAsync();

            var content = JsonSerializer.Deserialize<List<ContentViewModel>>(contentJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var userId = HttpContext.Session.GetString("UserId");

            List<Guid> favorites = new();

            if (!string.IsNullOrEmpty(userId))
            {
                var favRes = await client.GetAsync($"api/favorite/{userId}");
                var favJson = await favRes.Content.ReadAsStringAsync();

                var favItems = JsonSerializer.Deserialize<List<ContentViewModel>>(favJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                favorites = favItems.Select(x => x.Id).ToList();
            }

            ViewBag.Categories = categories;
            ViewBag.Selected = selectedId;
            ViewBag.Favorites = favorites;

            return View(content);
        }

        public async Task<IActionResult> Favorites()
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Auth");

            var client = _httpClientFactory.CreateClient("api");

            var response = await client.GetAsync($"api/favorite/{userId}");
            var json = await response.Content.ReadAsStringAsync();

            var data = JsonSerializer.Deserialize<List<ContentViewModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(data);
        }

    }
}
