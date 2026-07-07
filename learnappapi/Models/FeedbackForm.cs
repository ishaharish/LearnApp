using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace learnappapi.Models
{
    [Table("feedbackforms")] // 🟢 Forces mapping directly to your lowercase table name
    public class FeedbackForm
    {
        [Key]
        [Column("Id")] // 🟢 FIXED: Maps directly to the physical 'Id' column in MySQL Workbench
        public int Id { get; set; }

        [Required]
        [Column("InternshipId")]
        public int InternshipId { get; set; }

        [ForeignKey("InternshipId")]
        public Internship? Internship { get; set; }

        [Column("IsOpen")]
        public bool IsOpen { get; set; } = false;

        [Column("OpenedAt")]
        public DateTime? OpenedAt { get; set; }

        [Column("ClosedAt")]
        public DateTime? ClosedAt { get; set; }
    }
}