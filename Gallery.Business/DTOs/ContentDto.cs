using System;
using System.Collections.Generic;
using System.Text;

namespace Gallery.Business.DTOs
{
    public class ContentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string Type { get; set; }
        public string ThumbnailUrl { get; set; }

    }
}
