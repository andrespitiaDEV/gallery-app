using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Data.Interfaces
{
    public interface IFavoriteRepository
    {
        Task Add(Favorite entity);
        Task<List<Favorite>> GetByUser(Guid userId);
        Task Remove(Guid userId, Guid contentId);
        Task<bool> Exists(Guid userId, Guid contentId);
    }
}
