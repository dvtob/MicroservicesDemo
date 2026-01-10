using MediatR;
using OrderService.Domain.Models;
using OrderService.Domain.Services;

namespace OrderService.Application.Commands
{
    public class PostCreateOrderCommandHandler(IOrderService orderServices)
        : IRequestHandler<PostCreateOrderCommand, List<OrderResponse>>
    {
         public async Task<List<OrderResponse>> Handle(PostCreateOrderCommand request, CancellationToken cancellationToken)
         {
            return await orderServices.GetAllOrdersAsync();
         }
    }
}