using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace Gallery.Business.Security
{
    public class PasswordHasher
    {
        public string Hash(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
