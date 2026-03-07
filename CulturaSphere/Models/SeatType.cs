using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CulturaSphere.Models
{
    public class SeatType
    {
        public int SeatTypeId { get; set; }

        [Required]
        [StringLength(100)]
        public string TypeName { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int TotalSeats { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int AvailableSeats { get; set; }

        // Computed Property (Not stored in DB)
        [NotMapped]
        public bool IsSoldOut => AvailableSeats <= 0;

        // Computed Property for availability percentage
        [NotMapped]
        public double AvailabilityPercentage =>
            TotalSeats == 0 ? 0 :
            ((double)AvailableSeats / TotalSeats) * 100;

        // Foreign Key → Event
        [Required]
        public int EventId { get; set; }

        // 🔥 MUST BE NULLABLE
        public Event? Event { get; set; }
    }
}