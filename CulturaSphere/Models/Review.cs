using System;
using System.ComponentModel.DataAnnotations;

namespace CulturaSphere.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [Required]
        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
        public string Comment { get; set; }

        public DateTime ReviewDate { get; set; } = DateTime.Now;

        // Foreign Key → Event
        [Required]
        public int EventId { get; set; }

        // 🔥 MUST BE NULLABLE
        public Event? Event { get; set; }

        // Foreign Key → Identity User
        public string? UserId { get; set; }
    }
}
