using OrderService.Domain.Models;

namespace OrderService.Domain.Repository
{
    public interface IOrderRepository
    {
        Task AddAsync(OrderResponse order);
        Task UpdateAsync(OrderResponse order);
        Task DeleteAsync(OrderResponse order);
        Task SaveChangesAsync();
    }
}