namespace Automation_of_publishing_work.Server.DTO.Work
{
    public class WorkUploadDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public IFormFile? File { get; set; }
        public int AuthorId { get; set; }
    }
}
