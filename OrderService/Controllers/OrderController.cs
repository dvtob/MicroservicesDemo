using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Commands;
using OrderService.Application.Queries;

namespace OrderService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(IMediator mediator) : ControllerBase
    {
        [HttpGet("GetOrder")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orderResponse = await mediator.Send(new GetAllOrdersQuery());

            return Ok(orderResponse);
        }

        [HttpPost("CreateOrder")]
        public async Task<IActionResult> PostCreateOrder([FromBody] PostCreateOrderCommand command)
        {
            var orderId = await mediator.Send(command);

            return Ok(orderId);
        }
    }
}