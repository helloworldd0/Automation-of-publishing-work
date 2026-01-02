namespace Automation_of_publishing_work.Server.Models
{
    public class AuthorWork
    {
        public int AuthorWorkId { get; set; }
        public int AuthorId { get; set; }
        public User? Author { get; set; }
        public string? Title { get; set; } 
        public string? Description { get; set; }
        public string? Status { get; set; }
        public string? RejectReason { get; set; }
        public string? FilePath { get; set; }
    }
}
