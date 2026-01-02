namespace Automation_of_publishing_work.Server.DTO.Order
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public string? ClientName { get; set; }
        public string? BookTitle { get; set; }
        public decimal? PriceAtPurchase { get; set; }
        public string? DeliveryAddress { get; set; }
        public DateTime Date { get; set; }
    }
}
