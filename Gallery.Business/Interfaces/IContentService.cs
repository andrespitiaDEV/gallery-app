using Gallery.Business.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Business.Interfaces
{
    public interface IContentService
    {
        Task<List<ContentDto>> GetByCategory(Guid categoryId, int page, int size);
        Task<ContentDto> GetById(Guid id);
        Task<Guid> Create(CreateContentDto dto);
        Task Delete(Guid id);
    }
}
