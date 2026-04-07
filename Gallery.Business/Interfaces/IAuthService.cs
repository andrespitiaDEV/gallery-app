using System;
using System.Collections.Generic;
using System.Text;
using Gallery.Business.DTOs;
using Gallery.Entities;

namespace Gallery.Business.Interfaces
{

    public interface IAuthService
    {
        Task Register(RegisterDto dto);
        Task<User> Login(LoginDto dto);
    }
}
