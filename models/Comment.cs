using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogApi.Models
{
    public class Comment : BaseEntity
    {
        public string Text { get; set; } = string.Empty;

        //Foreign Key
        public Guid PostId { get; set; }
        public Guid UserId { get; set; }

        //Navigation Property
        public Post Post {get; set;} = null!;
        public User User {get; set;} = null!;

    }
}