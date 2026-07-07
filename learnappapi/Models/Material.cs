using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace learnappapi.Models
{
    [Table("materials")] // 🟢 Explicitly maps Entity Framework to your lowercase table
    public class Material
    {
        [Key]
        public int MaterialId { get; set; }

        [Required]
        public int InternshipId { get; set; }

        [ForeignKey("InternshipId")]
        public Internship? Internship { get; set; }

        [Required]
        [StringLength(300)] // 🟢 FIXED: Expanded from 200 to 300 to match your MySQL schema column rules
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(500)]
        public string Link { get; set; } = string.Empty;

        // Link | PDF | Video | Document | Article
        [StringLength(50)]
        public string MaterialType { get; set; } = "Link";

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}