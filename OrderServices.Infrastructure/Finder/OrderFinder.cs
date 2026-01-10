using OrderService.Domain.Finder;
using OrderService.Domain.Models;
using OrderService.Infrastructure.AppDbContext;
using OrderServices.Infrastructure.BaseRepository;

namespace OrderServices.Infrastructure.Finder
{
    public class OrderFinder : BaseRepository<OrderResponse>, IOrderFinder
    {
        public OrderFinder(OrderDBContext context) : base(context) { }
        public async Task<List<OrderResponse>> GetAllOrdersAsync()
        {
            return await GetAllAsync();
        }
        public async Task<OrderResponse?> GetOrderByIdAsync(int orderId)
        {
            return await GetByIdAsync(orderId);
        }
    }
}