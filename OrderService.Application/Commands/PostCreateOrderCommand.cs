using MediatR;
using OrderService.Domain.Models;

namespace OrderService.Application.Commands
{
    public record PostCreateOrderCommand() : IRequest<List<OrderResponse>>;
}