using Gallery.Business.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Business.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAll();
    }
}
