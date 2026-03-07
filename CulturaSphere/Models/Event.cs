using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CulturaSphere.Models
{
    public class Event
    {
        public int EventId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Required]
        public int VenueId { get; set; }
        public Venue? Venue { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        // 🔥 DO NOT MARK REQUIRED
        public ICollection<SeatType> SeatTypes { get; set; } = new List<SeatType>();
    }
}