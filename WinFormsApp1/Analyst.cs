using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp1
{
    public class Analyst
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(50)]
        // Unique index enforced in Fluent API
        public string CallSign { get; set; }

        [Required]
        [RegularExpression("^(L1|L2|L3)$", ErrorMessage = "Clearance Level must be L1, L2, or L3")]
        public string ClearanceLevel { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property: Lead Analyst for these Incidents
        public virtual ICollection<Incident> Incidents { get; set; } = new List<Incident>();
    }
}
