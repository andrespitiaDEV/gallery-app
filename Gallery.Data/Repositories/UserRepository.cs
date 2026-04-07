using Gallery.Data.Interfaces;
using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Gallery.Data.Repositories
{

    public class UserRepository : IUserRepository
    {
        private readonly GalleryDbContext _context;

        public UserRepository(GalleryDbContext context)
        {
            _context = context;
        }

        public async Task Add(User user)
        {
            await _context.User.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User> GetByEmail(string email)
        {
            return await _context.User
                .FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}
