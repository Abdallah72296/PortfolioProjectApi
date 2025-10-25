using MediatR;
using PortfolioProject.core.Responses;
using PortfolioprojectApi.core.Abstract;

namespace PortfolioprojectApi.Core.Features.Auth.Command
{
    public class ConfirmEmailCommand : IRequest<ApiResponse<string>>
    {
        public string UserId { get; set; }
        public string Token { get; set; }
    }


    public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, ApiResponse<string>>
    {
        private readonly IAuthService _authService;

        public ConfirmEmailCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ApiResponse<string>> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            return await _authService.ConfirmEmailAsync(request.UserId, request.Token);
        }
    }
}
