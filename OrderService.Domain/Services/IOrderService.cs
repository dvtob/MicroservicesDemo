using OrderService.Domain.Models;

namespace OrderService.Domain.Services
{
    public interface IOrderService
    {
        Task<List<OrderResponse>> GetAllOrdersAsync();
        Task<OrderResponse> CreateOrderAsync(OrderResponse order);
    }
}