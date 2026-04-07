using Gallery.Business.DTOs;
using Gallery.Business.Interfaces;
using Gallery.Business.Exceptions;
using Gallery.Data.Interfaces;
using Gallery.Data.Repositories;
using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Business.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepository _repository;

        public FavoriteService(IFavoriteRepository repository)
        {
            _repository = repository;
        }

        public async Task Add(CreateFavoriteDto dto)
        {
            if (dto.UserId == Guid.Empty || dto.ContentId == Guid.Empty)
                throw new BadRequestException("invalid data");

            if (await _repository.Exists(dto.UserId, dto.ContentId))
                throw new BadRequestException("already in favorites");

            var entity = new Favorite
            {
                UserId = dto.UserId,
                ContentId = dto.ContentId,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.Add(entity);
        }

        public async Task<List<ContentDto>> GetByUser(Guid userId)
        {
            var data = await _repository.GetByUser(userId);

            return data.Select(x => new ContentDto
            {
                Id = x.Content.Id,
                Title = x.Content.Title,
                Url = x.Content.Url,
                Type = x.Content.Type,
                ThumbnailUrl = x.Content.ThumbnailUrl
            }).ToList();
        }

        public async Task<bool> Toggle(CreateFavoriteDto dto)
        {
            if (dto.UserId == Guid.Empty || dto.ContentId == Guid.Empty)
                throw new BadRequestException("invalid data");

            var exists = await _repository.Exists(dto.UserId, dto.ContentId);

            if (exists)
            {
                await _repository.Remove(dto.UserId, dto.ContentId);
                return false;
            }

            await _repository.Add(new Favorite
            {
                UserId = dto.UserId,
                ContentId = dto.ContentId
            });

            return true;
        }
    }
}
