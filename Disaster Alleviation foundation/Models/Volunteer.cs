using System.ComponentModel.DataAnnotations;

namespace Disaster_Alleviation_foundation.Models
{
    public class Volunteer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string UserId { get; set; } // Azure AD user Id

        public string? FullName { get; set; }

        public string? Phone { get; set; }

        public string? Skills { get; set; }

        public ICollection<VolunteerTasks> Tasks { get; set; } = new List<VolunteerTasks>();
    }
}
