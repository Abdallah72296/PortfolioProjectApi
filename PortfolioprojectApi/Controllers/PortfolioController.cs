using MediatR;
using Microsoft.AspNetCore.Mvc;
using PortfolioProject.Base;
using PortfolioprojectApi.Core.Features.Portfolios.Commands;
using PortfolioprojectApi.Core.Features.Portfolios.Queries;

namespace PortfolioprojectApi.Controllers
{
    public class PortfolioController : AppControllerBase
    {
        public PortfolioController(IMediator mediator) : base(mediator) { }

        [HttpPost("AddPortfolio")]
        public async Task<IActionResult> CreatePortfolio([FromForm] AddPortfolioCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpGet("GetPortfolioByUsername/{username}")]
        public async Task<IActionResult> GetPortfolioByUsername(string username)
        {
            var result = await Mediator.Send(new GetPortfolioByUsernameQuery { Username = username });
            return NewResult(result);
        }
    }
}
