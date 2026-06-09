using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogApi.Models;

namespace BlogApi.Repositories
{
    public interface IPostRepository
    {
        Task<List<Post>> GetAllPostsWithCommentsAsync();
        Task<Post> GetPostByIdWithCommentsAsync(Guid id);
        Task<Post> CreatePostAsync(Post post);
    }
}