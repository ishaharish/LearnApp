using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace learnappapi.Models
{
    [Table("student_progress")]
    public class StudentProgress
    {
        [Key]
        [Column("ProgressId")]
        public int ProgressId { get; set; }

        [Required]
        [Column("student_id")] 
        public int StudentId { get; set; }

        [Required]
        [Column("MaterialId")]
        public int MaterialId { get; set; }

        [Column("CompletedAt")]
        public DateTime CompletedAt { get; set; } = DateTime.Now;

        [ForeignKey("MaterialId")]
        public virtual Material? Material { get; set; }
    }
}