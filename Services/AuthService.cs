using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogApi.Data;
using BlogApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthService(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }
        public async Task<AuthResponse?> LoginAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u=> u.Email == email);
            if(user == null)
                return null;
            bool isValid = BCrypt.Net.BCrypt.Verify(password,user.PasswordHash);
            
            if(!isValid)
                return null;

            var accessToken = _tokenService.GenerateToken(user);
            var refreshToken = _tokenService.GenerateToken(user);

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _context.SaveChangesAsync();
            
            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Username = user.Name,
                UserId = user.Id
            };
        }

        public async Task<AuthResponse?> RefreshTokenAsync(string refreshToken)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
            
            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                return null;
            
            var newAccessToken = _tokenService.GenerateToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken();
            
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _context.SaveChangesAsync();
            
            return new AuthResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                Username = user.Name,
                UserId = user.Id
            };
        }

        public async Task<User?> RegisterAsync(string name, string email, string password)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u=>u.Email == email || u.Name == name);
            if(existingUser != null)
                return null;
            var user = new User
            {
                Name = name,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public Guid UserId { get; set; }
}