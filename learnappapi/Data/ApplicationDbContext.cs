using Microsoft.EntityFrameworkCore;
using learnappapi.Models;

namespace learnappapi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Internship> Internships { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<FeedbackForm> FeedbackForms { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<EmailOtp> EmailOtps { get; set; }
        public DbSet<StudentProgress> StudentProgresses { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<QuizQuestion> QuizQuestions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ── 1. EXISTING UNIQUE INDEX CONSTRAINTS ─────────────────────────────────────────
            
            // A student can only apply once per internship
            modelBuilder.Entity<Application>()
                .HasIndex(a => new { a.UserId, a.InternshipId })
                .IsUnique();

            // Each internship has one feedback form
            modelBuilder.Entity<FeedbackForm>()
                .HasIndex(f => f.InternshipId)
                .IsUnique();


            // ── 2. EXPLICIT LOWERCASE TABLE NAMING MAPS ──────────────────────────────────────
            // This forces EF Core to match your exact lowercase MySQL Workbench schema names!
            
            modelBuilder.Entity<User>().ToTable("students");
            modelBuilder.Entity<Internship>().ToTable("internships");
            modelBuilder.Entity<Application>().ToTable("applications");
            modelBuilder.Entity<Feedback>().ToTable("feedbacks");
            modelBuilder.Entity<FeedbackForm>().ToTable("feedbackforms");
            modelBuilder.Entity<Material>().ToTable("materials");
            modelBuilder.Entity<EmailOtp>().ToTable("emailotps");
            modelBuilder.Entity<StudentProgress>().ToTable("tracks");
            modelBuilder.Entity<Assessment>().ToTable("assessments");
            modelBuilder.Entity<QuizQuestion>().ToTable("quiz_questions");


            // ── 3. 🟢 CRITICAL SCHEMATIC OVERRIDES FOR RECONCILING WORKBENCH STRUCTURE MATRIX ──
            // Explicitly map properties to the exact physical names and column types seen in your DB layout grids.
            
            modelBuilder.Entity<FeedbackForm>(entity =>
            {
                // Set primary key identifier column name to 'Id' to resolve the 500 entity error loop
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id");
                
                entity.Property(e => e.InternshipId).HasColumnName("InternshipId");
                
                // Explicitly converts bool over to C# integer rules to handle native MySQL tinyint(1) fields seamlessly
                entity.Property(e => e.IsOpen)
                    .HasColumnName("IsOpen")
                    .HasConversion<int>();
            });

            modelBuilder.Entity<Feedback>(entity =>
            {
                entity.HasKey(e => e.FeedbackId);
                entity.Property(e => e.FeedbackId).HasColumnName("FeedbackId");
                entity.Property(e => e.InternshipId).HasColumnName("InternshipId");
                entity.Property(e => e.UserId).HasColumnName("UserId");
                entity.Property(e => e.Rating).HasColumnName("Rating");
                entity.Property(e => e.Comment).HasColumnName("Comment");
                entity.Property(e => e.SubmittedAt).HasColumnName("SubmittedAt");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}