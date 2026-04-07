using Gallery.Data.Interfaces;
using Gallery.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace Gallery.Data.Repositories
{
    public class ContentRepository : IContentRepository
    {
        private readonly GalleryDbContext _context;

        public ContentRepository(GalleryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Content>> GetByCategory(Guid categoryId, int page, int size)
        {
            return await _context.Content
                .Where(x => x.CategoryId == categoryId)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();
        }

        public async Task<Content> GetById(Guid id)
        {
            return await _context.Content.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Add(Content entity)
        {
            await _context.Content.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CategoryExists(Guid categoryId)
        {
            return await _context.Category.AnyAsync(x => x.Id == categoryId);
        }

        public async Task Delete(Guid id)
        {
            var entity = await _context.Content.FindAsync(id);
            if (entity == null) return;

            _context.Content.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
