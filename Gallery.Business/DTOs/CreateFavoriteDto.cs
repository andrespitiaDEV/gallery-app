using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Gallery.Business.DTOs
{
    public class CreateFavoriteDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid ContentId { get; set; }
    }
}
