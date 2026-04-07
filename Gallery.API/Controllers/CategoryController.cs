using Microsoft.AspNetCore.Mvc;
using Gallery.Business;
using Gallery.Business.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _service.GetAll();
        return Ok(data);
    }
}