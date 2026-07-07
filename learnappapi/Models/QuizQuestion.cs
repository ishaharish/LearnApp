using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace learnappapi.Models
{
    [Table("quiz_questions")]
    public class QuizQuestion
    {
        [Key]
        [Column("QuestionId")]
        public int QuestionId { get; set; }

        [Required]
        [Column("AssessmentId")]
        public int AssessmentId { get; set; }

        [Required]
        [Column("QuestionText")]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("OptionA")]
        public string OptionA { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("OptionB")]
        public string OptionB { get; set; } = string.Empty;

        [StringLength(255)]
        [Column("OptionC")]
        public string OptionC { get; set; } = string.Empty;

        [StringLength(255)]
        [Column("OptionD")]
        public string OptionD { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Column("CorrectOption")]
        public string CorrectOption { get; set; } = "A";

        [ForeignKey("AssessmentId")]
        public virtual Assessment? Assessment { get; set; }
    }
}