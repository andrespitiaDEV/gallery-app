using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Entities
{
    public class Favorite
    {
        public Guid UserId { get; set; }
        public Guid ContentId { get; set; }
        public DateTime CreatedAt { get; set; }

        public User? User { get; set; }
        public Content? Content { get; set; }
    }
}
