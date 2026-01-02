using Automation_of_publishing_work.Server.Data;
using Automation_of_publishing_work.Server.Models;
using Automation_of_publishing_work.Server.DTO.Order;
using Microsoft.EntityFrameworkCore;

namespace Automation_of_publishing_work.Server.Services
{
    public class OrderService
    {
        private readonly PublishingDBContext context;

        public OrderService(PublishingDBContext context)
        {
            this.context = context;
        }

        public async Task<List<OrderDto>> GetAllAsync()
        {
            return await context.Orders
                .Join(context.Users,
                      o => o.ClientId,
                      u => u.UserId,
                      (o, u) => new { o, u })
                .Join(context.Books,
                      ou => ou.o.BookId,
                      b => b.BookId,
                      (ou, b) => new OrderDto
                      {
                          OrderId = ou.o.OrderId,
                          ClientName = ou.u.LastName + " " + ou.u.FirstName,
                          BookTitle = b.Title,
                          PriceAtPurchase = ou.o.PriceAtPurchase,
                          DeliveryAddress = ou.o.DeliveryAddress,
                          Date = ou.o.Date
                      })
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await context.Orders.FindAsync(id);
        }

        public async Task<Order> CreateAsync(int clientId, int bookId, decimal price, string deliveryAddress)
        {
            var book = await context.Books.FindAsync(bookId);

            book.Count -= 1;

            var order = new Order
            {
                ClientId = clientId,
                BookId = bookId,
                PriceAtPurchase = price,
                DeliveryAddress = deliveryAddress,
                Date = DateTime.Now
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();
            return order;
        }

        public async Task<List<OrderDto>> GetOrdersByUserIdAsync(int userId)
        {
            return await context.Orders
                .Where(o => o.ClientId == userId)
                .Join(context.Books,
                      o => o.BookId,
                      b => b.BookId,
                      (o, b) => new OrderDto
                      {
                          OrderId = o.OrderId,
                          BookTitle = b.Title,
                          PriceAtPurchase = o.PriceAtPurchase,
                          DeliveryAddress = o.DeliveryAddress,
                          Date = o.Date
                      })
                .ToListAsync();
        }
    }
}