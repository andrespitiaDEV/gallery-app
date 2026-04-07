using Gallery.Business.DTOs;
using Gallery.Business.Interfaces;
using Gallery.Data.Interfaces;
using Gallery.Data.Repositories;
using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Gallery.Business.Exceptions;

namespace Gallery.Business.Services
{
    public class ContentService : IContentService
    {
        private readonly IContentRepository _repository;

        public ContentService(IContentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ContentDto>> GetByCategory(Guid categoryId, int page, int size)
        {
            if (categoryId == Guid.Empty)
                throw new BadRequestException("invalid category");

            var data = await _repository.GetByCategory(categoryId, page, size);

            return data.Select(x => new ContentDto
            {
                Id = x.Id,
                Title = x.Title,
                Url = x.Url,
                Type = x.Type,
                ThumbnailUrl = x.ThumbnailUrl
            }).ToList();
        }

        public async Task<ContentDto> GetById(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("invalid id");

            var data = await _repository.GetById(id);

            if (data == null)
                throw new NotFoundException("content not found");

            return new ContentDto
            {
                Id = data.Id,
                Title = data.Title,
                Url = data.Url,
                Type = data.Type,
                ThumbnailUrl = data.ThumbnailUrl
            };
        }

        public async Task<Guid> Create(CreateContentDto dto)
        {
            if (!await _repository.CategoryExists(dto.CategoryId))
                throw new BadRequestException("category does not exist");

            var entity = new Content
            {
                Id = Guid.NewGuid(),
                CategoryId = dto.CategoryId,
                Title = dto.Title,
                Url = dto.Url,
                Type = dto.Type,
                ThumbnailUrl = dto.ThumbnailUrl,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.Add(entity);

            return entity.Id;
        }
        public async Task Delete(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("invalid id");

            var data = await _repository.GetById(id);

            if (data == null)
                throw new NotFoundException("content not found");

            await _repository.Delete(id);
        }
    }
}
