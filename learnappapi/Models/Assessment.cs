using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace learnappapi.Models
{
    [Table("assessments")]
    public class Assessment
    {
        [Key]
        [Column("AssessmentId")]
        public int AssessmentId { get; set; }

        [Required]
        [Column("InternshipId")]
        public int InternshipId { get; set; }

        [Required]
        [StringLength(255)]
        [Column("Title")]
        public string Title { get; set; } = string.Empty;

        [Column("MinimumPassingScore")]
        public int MinimumPassingScore { get; set; } = 70;

        [Column("TotalQuestions")]
        public int TotalQuestions { get; set; } = 0;

        [ForeignKey("InternshipId")]
        public virtual Internship? Internship { get; set; }

        public virtual ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
    }
}