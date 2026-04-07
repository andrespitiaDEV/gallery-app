using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Entities
{
    public class Category
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
    