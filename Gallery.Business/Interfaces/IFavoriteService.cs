using Gallery.Business.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Business.Interfaces
{
    public interface IFavoriteService
    {
        Task<List<ContentDto>> GetByUser(Guid userId);
        Task<bool> Toggle(CreateFavoriteDto dto);
    }
}
