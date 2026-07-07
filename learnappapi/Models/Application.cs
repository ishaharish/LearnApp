using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace learnappapi.Models
{
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public int UserId { get; set; }
        
        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required]
        public int InternshipId { get; set; }
        
        [ForeignKey("InternshipId")]
        public Internship? Internship { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

        // ==========================================
        // CERTIFICATE & COMPLETION TRACKING FIELDS
        // ==========================================
        public string? CertificateUrl { get; set; }
        
        public DateTime? CompletedAt { get; set; }
    }
}