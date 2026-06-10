using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogApi.Models;

namespace BlogApi.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(string name, string email, string password);
        Task<AuthResponse?> LoginAsync(string email, string password);
        Task<AuthResponse?> RefreshTokenAsync(string refreshToken);
    }
}