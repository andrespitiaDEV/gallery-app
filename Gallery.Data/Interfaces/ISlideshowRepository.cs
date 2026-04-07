using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Data.Interfaces
{
    public interface ISlideshowRepository
    {
        Task<SlideshowConfig> GetByUser(Guid userId);
        Task Save(SlideshowConfig config);
    }
}
