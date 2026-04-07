using Gallery.Data.Interfaces;
using Gallery.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Data.Repositories
{
    public class SlideshowRepository : ISlideshowRepository
    {
        private readonly GalleryDbContext _context;

        public SlideshowRepository(GalleryDbContext context)
        {
            _context = context;
        }

        public async Task<SlideshowConfig> GetByUser(Guid userId)
        {
            return await _context.SlideshowConfig
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task Save(SlideshowConfig config)
        {
            var existing = await GetByUser(config.UserId);

            if (existing == null)
            {
                await _context.SlideshowConfig.AddAsync(config);
            }
            else
            {
                existing.ImageDuration = config.ImageDuration;
            }

            await _context.SaveChangesAsync();
        }
    }
}
