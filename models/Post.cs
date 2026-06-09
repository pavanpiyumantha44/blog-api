using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogApi.Models
{
    public class Post : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        //Foreign Key
        public Guid UserId { get; set; }

        //Navigation Property
        public User User {get; set;} = null!;
        public List<Comment> Comments {get; set;} = new List<Comment>();
        
    }
}