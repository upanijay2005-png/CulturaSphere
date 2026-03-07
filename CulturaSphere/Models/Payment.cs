using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CulturaSphere.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [Required]
        [StringLength(20)]
        public string TransactionId { get; set; }

        // Store only last 4 digits
        [StringLength(4)]
        public string? CardNumber { get; set; }

        // Never store CVV
        public string? CVV { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public int BookingId { get; set; }
        public Booking Booking { get; set; }
    }
}