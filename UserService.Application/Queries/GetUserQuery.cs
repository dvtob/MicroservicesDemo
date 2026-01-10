using MediatR;
using UserService.Domain.Models;

namespace UserService.Application.Queries
{
    public record GetUserQuery()
        : IRequest<UserResponse>;
}