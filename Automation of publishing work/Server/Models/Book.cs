using System.ComponentModel.DataAnnotations.Schema;

namespace Automation_of_publishing_work.Server.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Author { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        public int Count { get; set; }
        public List<Order> Orders { get; set; } = new();
    }
}
