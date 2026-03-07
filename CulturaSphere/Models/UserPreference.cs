using System.ComponentModel.DataAnnotations;

namespace CulturaSphere.Models
{
    public class UserPreference
    {
        public int UserPreferenceId { get; set; }

        [Required]
        public string UserId { get; set; }

        public ApplicationUser User { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public Category Category { get; set; }
    }
}