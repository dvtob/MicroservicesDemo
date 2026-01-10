using MediatR;
using PaymentService.Domain.Models;

namespace PaymentService.Application.Queries
{
    public record GetPaymentQuery()
        : IRequest<PaymentResponse>;
}