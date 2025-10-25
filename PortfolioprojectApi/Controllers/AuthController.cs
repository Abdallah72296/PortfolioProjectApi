using MediatR;
using Microsoft.AspNetCore.Mvc;
using PortfolioProject.Base;
using PortfolioprojectApi.Core.Features.Auth.Command;

namespace PortfolioprojectApi.Controllers
{
    [Route("api/[controller]")]
    public class AuthController : AppControllerBase
    {
        public AuthController(IMediator mediator) : base(mediator) { }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            var command = new ConfirmEmailCommand { UserId = userId, Token = token };
            var result = await Mediator.Send(command);
            return NewResult(result);
        }
    }
}
