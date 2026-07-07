using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace learnappapi.Models
{
    [Table("students")]
    public class User
    {
        [Key]
        [Column("student_id")]
        public int Id { get; set; }

        [Column("name")]
        public string FullName { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("password_hash")]
        public string PasswordHash { get; set; } = string.Empty;

        [Column("role")]
        public string Role { get; set; } = "Student";

        [Column("cgpa")]
        public decimal? Cgpa { get; set; }

        [Column("backlogs")]
        public int? Backlogs { get; set; }

        [Column("college")]
        [StringLength(200)]
        public string College { get; set; } = string.Empty;

        [Column("department")]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Column("year")]
        public int Year { get; set; } = 1;

        [Column("is_email_verified")]
        public bool IsEmailVerified { get; set; } = false;
    }
}