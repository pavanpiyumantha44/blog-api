using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogApi.Data;
using BlogApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext _context;

        public PostRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Post> CreatePostAsync(Post post)
        {
            await _context.Posts.AddAsync(post);
            await _context.SaveChangesAsync();
            return post;
        }

        public async Task DeleteAsync(Guid id)
        {
            var post = await GetByIdAsync(id);
            if(post != null)
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Post>> GetAllPostsWithCommentsAsync()
        {
            return await _context.Posts
                                .Include(p=> p.User)
                                .Include(p=> p.Comments)
                                .ThenInclude(c=>c.User)
                                .ToListAsync();
        }

        public async Task<Post?> GetByIdAsync(Guid id)
        {
            if(id == Guid.Empty)
                return null;
            
            Post post = await _context.Posts.FirstOrDefaultAsync(p=> p.Id == id);
            return post;
        }

        public async Task<Post> GetPostByIdWithCommentsAsync(Guid id)
        {
            if (id == Guid.Empty)
                return null;
            return await _context.Posts
                                .Include(p => p.User)
                                .Include(p => p.Comments)
                                .ThenInclude(c => c.User)
                                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdateAsync(Post post)
        {
            _context.Posts.Update(post);
            await _context.SaveChangesAsync();
        }
    }
}