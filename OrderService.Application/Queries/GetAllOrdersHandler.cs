using MediatR;
using OrderService.Domain.Models;
using OrderService.Domain.Services;

namespace OrderService.Application.Queries
{
    public class GetAllOrdersHandler(IOrderService orderServices)
        :IRequestHandler<GetAllOrdersQuery, List<OrderResponse>>
    {
        public async Task<List<OrderResponse>> Handle(GetAllOrdersQuery request,CancellationToken cancellationToken)
        {
            return await orderServices.GetAllOrdersAsync();
        }
    }
}