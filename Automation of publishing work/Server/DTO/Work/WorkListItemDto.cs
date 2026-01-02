namespace Automation_of_publishing_work.Server.DTO.Work
{
    public class WorkListItemDto
    {
        public int WorkId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? AuthorName { get; set; }
        public string? Status { get; set; }
        public string? RejectReason { get; set; }
        public string? FilePath { get; set; }
    }
}
