using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Disaster_Alleviation_foundation.Models
{
    public class VolunteerTasks
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime ScheduledAt { get; set; }

        public int? VolunteerId { get; set; }
        [ForeignKey(nameof(VolunteerId))]
        public Volunteer Volunteer { get; set; }

        public string Status { get; set; } = "Open"; // Open, Assigned, Completed
    }
}
