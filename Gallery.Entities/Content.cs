using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Entities
{
    public class Content
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public required string Title { get; set; }
        public required string Url { get; set; }
        public required string Type { get; set; }
        public required string ThumbnailUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        public Category? Category { get; set; }
    }
}
