using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp1
{
    public enum SeverityLevel
    {
        Critical,
        High,
        Medium,
        Low
    }

    public enum IncidentStatus
    {
        Open,
        Investigating,
        Resolved
    }

    public class Incident
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public SeverityLevel Severity { get; set; }

        [Required]
        public IncidentStatus Status { get; set; }

        public DateTime ReportedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public int? AnalystId { get; set; }

        [ForeignKey("AnalystId")]
        public virtual Analyst Analyst { get; set; }

        public virtual ICollection<EvidenceArtifact> EvidenceArtifacts { get; set; } = new List<EvidenceArtifact>();
        
        public virtual ICollection<Asset> Assets { get; set; } = new List<Asset>();
    }
}
