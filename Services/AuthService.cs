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
        public async Task<string?> LoginAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u=> u.Email == email);
            if(user == null)
                return null;
            bool isValid = BCrypt.Net.BCrypt.Verify(password,user.PasswordHash);
            
            if(!isValid)
                return null;
            
            return _tokenService.GenerateToken(user);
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