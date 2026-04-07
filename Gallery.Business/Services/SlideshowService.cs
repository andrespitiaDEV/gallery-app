using Gallery.Data.Interfaces;
using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Gallery.Business.Interfaces;

namespace Gallery.Business.Services
{
    public class SlideshowService : ISlideshowService
    {
        private readonly ISlideshowRepository _repo;

        public SlideshowService(ISlideshowRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> GetDuration(Guid userId)
        {
            var config = await _repo.GetByUser(userId);
            return config?.ImageDuration ?? 3;
        }

        public async Task Save(Guid userId, int duration)
        {
            await _repo.Save(new SlideshowConfig
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ImageDuration = duration,
                CreatedAt = DateTime.UtcNow
            });
        }
    }
}
