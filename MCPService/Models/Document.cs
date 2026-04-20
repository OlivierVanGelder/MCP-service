namespace MCPService.Models
{

    public class Document
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string FileName { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }

        public string StoragePath { get; set; }
        public string ProcessedText { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}