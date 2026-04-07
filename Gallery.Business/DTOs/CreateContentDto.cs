using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Gallery.Business.DTOs
{
    public class CreateContentDto
    {
        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [Required]
        public string Url { get; set; }

        [Required]
        [RegularExpression("image|video")]
        public string Type { get; set; }

        public string ThumbnailUrl { get; set; }
    }
}
