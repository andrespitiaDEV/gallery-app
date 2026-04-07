using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Business.Interfaces
{
    public interface ISlideshowService
    {
        Task<int> GetDuration(Guid userId);
        Task Save(Guid userId, int duration);
    }
}
