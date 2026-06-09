using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlogApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BlogApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly IPostRepository _postRepository;

        public PostsController(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var posts = await _postRepository.GetAllPostsWithCommentsAsync();
            if (posts == null || !posts.Any())
                return NotFound("No posts found.");
            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            if(id == Guid.Empty)
                return BadRequest("Invalid post ID.");
            var post = await _postRepository.GetPostByIdWithCommentsAsync(id);
            if (post == null)
                return NotFound($"Post with ID {id} not found.");
            return Ok(post);
        }
        
    }
}