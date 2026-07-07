using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace learnappapi.Models
{
    public class Internship
    {
        [Key]
        public int InternshipId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(100)]
        public string Domain { get; set; } = string.Empty;

        [StringLength(100)]
        public string Duration { get; set; } = string.Empty;

        [StringLength(100)]
        public string Location { get; set; } = "Remote";

        // ── Eligibility Criteria ──────────────────────────
        [Column(TypeName = "decimal(4,2)")]
        public decimal MinCgpa { get; set; } = 0;

        public int MaxBacklogs { get; set; } = 0;   // 0 = no backlogs allowed

        // ── Slot Management ───────────────────────────────
        public int MaxSlots { get; set; } = 10;

        public int FilledSlots { get; set; } = 0;

        // ── Time Limit ────────────────────────────────────
        public DateTime Deadline { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ── Navigation ────────────────────────────────────
        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<Material> Materials { get; set; } = new List<Material>();
    }
}