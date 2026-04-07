using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Data.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAll();
    }
}
