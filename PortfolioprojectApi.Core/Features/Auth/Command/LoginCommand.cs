using MediatR;
using PortfolioProject.core.Responses;
using PortfolioprojectApi.core.Abstract;

namespace PortfolioprojectApi.Core.Features.Auth.Command
{
    #region   LoginCommand
    public class LoginCommand : IRequest<ApiResponse<string>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    #endregion

    #region
    public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<string>>
    {
        private readonly IAuthService _authService;

        public LoginCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<ApiResponse<string>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            return await _authService.LoginAsync(request.Email, request.Password);
        }
    }
    #endregion
}
