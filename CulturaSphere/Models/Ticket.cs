using System.ComponentModel.DataAnnotations;

namespace CulturaSphere.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }

        [Required]
        public int Quantity { get; set; }

        // FK → Booking
        public int BookingId { get; set; }
        public Booking Booking { get; set; }

        // FK → SeatType
        public int SeatTypeId { get; set; }
        public SeatType SeatType { get; set; }
    }
}
