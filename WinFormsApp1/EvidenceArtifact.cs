using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp1
{
    public class EvidenceArtifact
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; }

        [Required]
        [MaxLength(64)] // Common hash length (e.g. SHA-256 is 64 hex chars)
        public string FileHash { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public DateTime CollectedAt { get; set; } = DateTime.Now;

        // Navigation Property
        public int IncidentId { get; set; }

        [ForeignKey("IncidentId")]
        public virtual Incident Incident { get; set; }
    }
}
