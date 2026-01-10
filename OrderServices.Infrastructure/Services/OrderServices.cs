using OrderService.Domain.Finder;
using OrderService.Domain.Models;
using OrderService.Domain.Repository;
using OrderService.Domain.Services;

namespace OrderService.Infrastructure.Services
{
    public class OrderServices : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderFinder _orderFinder;

        public OrderServices(
            IOrderRepository orderRepository,
            IOrderFinder orderFinder)
        {
            _orderRepository = orderRepository;
            _orderFinder = orderFinder;
        }

        public async Task<OrderResponse> CreateOrderAsync(OrderResponse order)
        {
            if (order == null) 
                throw new ArgumentNullException(nameof(order));
            
            if (order.TotalAmount <= 0)
                throw new ArgumentNullException(Domain.Utils.Constants.VALIDATE);

            order.OrderDate = DateTime.UtcNow;
            order.Status = "CREATED";
            order.CreatedAt = DateTime.UtcNow;

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            return order;
        }

        public async Task<List<OrderResponse>> GetAllOrdersAsync()
        {
            var orders = await _orderFinder.GetAllOrdersAsync();

            return orders;
        }
    }
} 