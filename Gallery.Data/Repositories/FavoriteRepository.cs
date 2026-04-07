using Gallery.Data.Interfaces;
using Gallery.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Data.Repositories
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly GalleryDbContext _context;

        public FavoriteRepository(GalleryDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Exists(Guid userId, Guid contentId)
        {
            return await _context.Favorite
                .AnyAsync(x => x.UserId == userId && x.ContentId == contentId);
        }

        public async Task Add(Favorite entity)
        {
            await _context.Favorite.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Favorite>> GetByUser(Guid userId)
        {
            return await _context.Favorite
                .Include(x => x.Content)
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        public async Task Remove(Guid userId, Guid contentId)
        {
            var entity = await _context.Favorite
                .FirstOrDefaultAsync(x => x.UserId == userId && x.ContentId == contentId);

            if (entity == null) return;

            _context.Favorite.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
