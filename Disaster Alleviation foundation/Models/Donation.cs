using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Disaster_Alleviation_foundation.Models
{
    public class Donation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string ResourceType { get; set; } // e.g., Food, Clothing, Medical

        public string? Description { get; set; }

        public int Quantity { get; set; }

        public DateTime DonatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public required string DonorId { get; set; }
        [ForeignKey(nameof(DonorId))]
        public ApplicationUser? Donor { get; set; }

        // Distribution status
        public string Status { get; set; } = "Available";
    }
}
