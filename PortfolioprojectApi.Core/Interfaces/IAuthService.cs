using PortfolioProject.core.Responses;

namespace PortfolioprojectApi.core.Abstract
{
    public interface IAuthService
    {
        Task<ApiResponse<string>> RegisterAsync(string username, string email, string password);
        Task<ApiResponse<string>> ConfirmEmailAsync(string userId, string token);

        Task<ApiResponse<string>> LoginAsync(string email, string password);
    }
}
