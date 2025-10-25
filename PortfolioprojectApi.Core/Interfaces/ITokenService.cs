using Microsoft.AspNetCore.Identity;

namespace PortfolioProject.core.Interfaces
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(IdentityUser user);
    }
}
