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

        public int EventId { get; set; }
        public Event Event { get; set; }

        public string UserId { get; set; }

        
        public ICollection<Ticket> Tickets { get; set; }

        
        public Payment Payment { get; set; }
    }
}
