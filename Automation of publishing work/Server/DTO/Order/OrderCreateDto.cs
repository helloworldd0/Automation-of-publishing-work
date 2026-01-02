namespace Automation_of_publishing_work.Server.DTO.Order
{
    public class OrderCreateDto
    {
        public int ClientId { get; set; }
        public int BookId { get; set; }
        public decimal Price { get; set; }
        public string? DeliveryAddress { get; set; }
    }
}
