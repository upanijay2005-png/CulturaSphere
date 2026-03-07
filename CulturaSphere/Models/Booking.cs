using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CulturaSphere.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; }

        // FK → Event
        public int EventId { get; set; }
        public Event Event { get; set; }

        // FK → Identity User
        public string UserId { get; set; }

        // Navigation
        public ICollection<Ticket> Tickets { get; set; }

        // 🔥 ADD THIS
        public Payment Payment { get; set; }
    }
}
