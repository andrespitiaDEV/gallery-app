using Gallery.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace Gallery.Web.Controllers
{
    public class ContentController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ContentController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Create()
        {
            var client = _httpClientFactory.CreateClient("api");

            var response = await client.GetAsync("api/category");
            var json = await response.Content.ReadAsStringAsync();

            var categories = JsonSerializer.Deserialize<List<CategoryViewModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            ViewBag.Categories = categories;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateContentViewModel model)
        {
            var client = _httpClientFactory.CreateClient("api");

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/content", content);

            if (!response.IsSuccessStatusCode)
                return View(model);

            return RedirectToAction("Index", "Home");
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            var client = _httpClientFactory.CreateClient("api");

            await client.DeleteAsync($"api/content/{id}");

            return Ok();
        }
    }
}
