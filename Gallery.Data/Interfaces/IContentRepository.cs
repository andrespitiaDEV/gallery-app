using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Data.Interfaces
{
    public interface IContentRepository
    {
        Task<List<Content>> GetByCategory(Guid categoryId, int page, int size);
        Task<Content> GetById(Guid id);
        Task Add(Content entity);
        Task<bool> CategoryExists(Guid categoryId);
        Task Delete(Guid id);
    }
}
