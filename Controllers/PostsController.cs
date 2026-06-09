using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using BlogApi.Models;
using BlogApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogApi.Controllers;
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
        
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreatePostRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if(userIdClaim == null)
                return Unauthorized();
            
            var post = new Post
            {
                Title = request.Title,
                Content = request.Content,
                UserId = Guid.Parse(userIdClaim.Value),
                CreatedAt = DateTime.UtcNow
            };

            var created = await _postRepository.CreatePostAsync(post);
            return CreatedAtAction(nameof(GetById), new {id=created.Id}, created);
    }
}
public class CreatePostRequest
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}