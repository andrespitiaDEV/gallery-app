using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Gallery.Data.Seed
{
    public class DataSeeder
    {
        private readonly GalleryDbContext _context;

        public DataSeeder(GalleryDbContext context)
        {
            _context = context;
        }

        public async Task Seed()
        {
            if (await _context.Content.AnyAsync())
                return;

            var categories = new List<Category>
            {
                new Category { Id = Guid.NewGuid(), Name = "Naturaleza", Description = "Contenido relacionado con la naturaleza", CreatedAt = DateTime.UtcNow },
                new Category { Id = Guid.NewGuid(), Name = "Tecnologia", Description = "Contenido relacionado con tecnologia", CreatedAt = DateTime.UtcNow },
                new Category { Id = Guid.NewGuid(), Name = "Arte", Description = "Contenido relaiconado con arte",CreatedAt = DateTime.UtcNow }
            };

            await _context.Category.AddRangeAsync(categories);

            var random = new Random();
            var contents = new List<Content>();
            if (!_context.Category.Any()) 
            {
                for (int i = 0; i < 30; i++)
                {
                    var category = categories[random.Next(categories.Count)];

                    contents.Add(new Content
                    {
                        Id = Guid.NewGuid(),
                        CategoryId = category.Id,
                        Title = $"Imagen {i + 1}",
                        Url = $"https://picsum.photos/800/600?random={i}",
                        Type = "image",
                        ThumbnailUrl = $"https://picsum.photos/200/150?random={i}",
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            var videos = new List<string>
            {
                "dQw4w9WgXcQ",
                "3JZ_D3ELwOQ",
                "L_jWHffIx5E",
                "kXYiU_JCYtU",
                "fJ9rUzIMcZQ"
            };

            if (!_context.Content.Any())
            {
                foreach (var v in videos)
                {
                    var category = categories[random.Next(categories.Count)];

                    contents.Add(new Content
                    {
                        Id = Guid.NewGuid(),
                        CategoryId = category.Id,
                        Title = "Video",
                        Url = $"https://www.youtube.com/embed/{v}",
                        Type = "video",
                        ThumbnailUrl = $"https://img.youtube.com/vi/{v}/0.jpg",
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            await _context.Content.AddRangeAsync(contents);

            await _context.SaveChangesAsync();
        }
    }
}