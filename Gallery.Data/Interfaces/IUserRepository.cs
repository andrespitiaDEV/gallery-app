using System;
using System.Collections.Generic;
using System.Text;
using Gallery.Entities;

namespace Gallery.Data.Interfaces
{
    public interface IUserRepository
    {
        Task Add(User user);
        Task<User> GetByEmail(string email);
    }
}
