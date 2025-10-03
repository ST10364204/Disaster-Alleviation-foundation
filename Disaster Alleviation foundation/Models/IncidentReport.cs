using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Disaster_Alleviation_foundation.Models
{
    public class IncidentReport
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required]
        public required string Description { get; set; }

        public string? Location { get; set; }

        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;

        // Severity: Low/Medium/High
        public string? Severity { get; set; }

        // Who reported (Azure AD user Id)
        [Required]
        public required string ReporterId { get; set; }
        [ForeignKey(nameof(ReporterId))]
        public ApplicationUser? Reporter { get; set; }
    }
}
