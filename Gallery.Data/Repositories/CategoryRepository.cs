using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Gallery.Data.Interfaces;


namespace Gallery.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly GalleryDbContext _context;

        public CategoryRepository(GalleryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAll()
        {
            return await _context.Category.ToListAsync();
        }
    }
}
