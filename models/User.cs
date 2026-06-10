using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogApi.Models
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? RefreshToken {get; set;}
        public DateTime RefreshTokenExpiryTime {get; set;}

        //Navigation Property
        public List<Post> Posts {get; set;} = new List<Post>();
        public List<Comment> Comments { get; set; } = new();
    }
}