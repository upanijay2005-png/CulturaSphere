using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CulturaSphere.Models
{
    public class Inquiry
    {
        public int InquiryId { get; set; }

        [Required]
        public string InquiryCategory { get; set; }

        public int? EventId { get; set; }
        public Event? Event { get; set; }

        public int? BookingId { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Message { get; set; }

        // Admin tracking
        public string Status { get; set; } = "Pending";

        public string? AdminResponse { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? RespondedAt { get; set; }
    }
}