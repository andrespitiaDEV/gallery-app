using Gallery.Business.DTOs;
using Gallery.Business.Interfaces;
using Gallery.Data;
using Gallery.Data.Repositories;
using Gallery.Entities;
using Gallery.Data.Interfaces;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoryDto>> GetAll()
    {
        var data = await _repository.GetAll();

        return data.Select(x => new CategoryDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
    }
}   