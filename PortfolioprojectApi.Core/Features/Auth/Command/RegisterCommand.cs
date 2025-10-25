using MediatR;
using PortfolioProject.core.Responses;
using PortfolioprojectApi.core.Abstract;

namespace PortfolioprojectApi.Core.Features.Auth.Command
{
    public class RegisterCommand : IRequest<ApiResponse<string>>
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<string>>
    {
        private readonly IAuthService _authService;

        public RegisterCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ApiResponse<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            return await _authService.RegisterAsync(request.Username, request.Email, request.Password);
        }
    }



}
