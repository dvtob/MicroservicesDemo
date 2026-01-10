using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.Queries;

namespace PaymentService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentContoller(IMediator mediator) : ControllerBase
    {
        [HttpGet("GetPayment")]
        public async Task<IActionResult> GetOrder()
        {
            var paymentResponse = await mediator.Send(new GetPaymentQuery());

            return Ok(paymentResponse);
        }
    }
}