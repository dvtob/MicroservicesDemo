using OrderService.Domain.Models;

namespace OrderService.Domain.Finder
{
    public interface IOrderFinder
    {
        Task<List<OrderResponse>> GetAllOrdersAsync();
        Task<OrderResponse?> GetOrderByIdAsync(int orderId);
    }
} 