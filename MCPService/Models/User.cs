namespace MCPService.Models
{

    public class User
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string AISummary { get; set; }
    }
}