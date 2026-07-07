namespace learnappapi.DTOs
{
    public class AdminCreateInternshipDto //
    {
        public string Title { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double MinCgpa { get; set; }
        public int MaxBacklogs { get; set; }
        public string Duration { get; set; } = string.Empty;
    }
}