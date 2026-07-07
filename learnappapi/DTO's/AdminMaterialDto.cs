namespace learnappapi.DTOs
{
    public class AdminMaterialDto
    {
        public int InternshipId { get; set; }
        public int ChapterNumber { get; set; }
        public string ChapterName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ReadingLink { get; set; } = string.Empty;
    }
}