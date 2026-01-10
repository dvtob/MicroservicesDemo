using MediatR;
using OrderService.Domain.Models;

namespace OrderService.Application.Queries
{
    public record GetAllOrdersQuery() : IRequest<List<OrderResponse>>;
}