namespace Automation_of_publishing_work.Server.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int ClientId { get; set; }
        public User? Client { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public decimal PriceAtPurchase { get; set; }
        public string? DeliveryAddress { get; set; }
        public DateTime Date { get; set; }
    }
}
