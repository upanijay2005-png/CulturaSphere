using System.ComponentModel.DataAnnotations;

namespace CulturaSphere.Models
{
    public class Venue
    {
        public int VenueId { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; }

        [Range(1, 100000)]
        public int Capacity { get; set; }
    }
}
