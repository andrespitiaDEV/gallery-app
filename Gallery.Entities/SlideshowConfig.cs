using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Entities
{
    public class SlideshowConfig
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public int ImageDuration { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; }
    }
}
