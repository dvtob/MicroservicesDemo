using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserService.Application.Queries;

namespace UserService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IMediator mediator): ControllerBase
    {
        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            var userResponse = await mediator.Send(new GetUserQuery());

            return Ok(userResponse);
        }
    }
}