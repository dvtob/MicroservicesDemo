using OrderService.Domain.Models;
using OrderService.Domain.Repository;

namespace OrderService.Infrastructure.Repository
{
    public class OrderRepository : IOrderRepository 
    { 
        public Task AddAsync(OrderResponse order) 
        { 
            throw new NotImplementedException(); 
        } 
        public Task DeleteAsync(OrderResponse order) 
        { 
            throw new NotImplementedException(); 
        } 
        public Task UpdateAsync(OrderResponse order) 
        { 
            throw new NotImplementedException(); 
        }
        public Task SaveChangesAsync()
        {
            throw new NotImplementedException();
        }
    }
}