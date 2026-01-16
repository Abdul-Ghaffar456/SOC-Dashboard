using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WinFormsApp1
{
    public class Asset
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Hostname { get; set; }

        [Required]
        [RegularExpression(@"^(?:[0-9]{1,3}\.){3}[0-9]{1,3}$", ErrorMessage = "Invalid IP Address format")]
        public string IPAddress { get; set; }

        [MaxLength(100)]
        public string OSVersion { get; set; }

        [Range(1, 10, ErrorMessage = "Criticality Score must be between 1 and 10")]
        public int CriticalityScore { get; set; }

        // Navigation Property: Many-to-Many with Incidents
        public virtual ICollection<Incident> Incidents { get; set; } = new List<Incident>();
    }
}
