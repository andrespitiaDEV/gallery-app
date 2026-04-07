using Gallery.Business.DTOs;
using Gallery.Business.Exceptions;
using Gallery.Business.Interfaces;
using Gallery.Business.Security;
using Gallery.Data.Repositories;
using Gallery.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Gallery.Data.Interfaces;

namespace Gallery.Business.Services
{

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repository;
        private readonly PasswordHasher _hasher;

        public AuthService(IUserRepository repository, PasswordHasher hasher)
        {
            _repository = repository;
            _hasher = hasher;
        }

        public async Task Register(RegisterDto dto)
        {
            var existing = await _repository.GetByEmail(dto.Email);

            if (existing != null)
                throw new BadRequestException("email already exists");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = _hasher.Hash(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            await _repository.Add(user);
        }

        public async Task<User> Login(LoginDto dto)
        {
            var user = await _repository.GetByEmail(dto.Email);

            if (user == null)
                throw new NotFoundException("user not found");

            var hash = _hasher.Hash(dto.Password);

            if (user.PasswordHash != hash)
                throw new BadRequestException("invalid credentials");

            return user;
        }
    }
}
