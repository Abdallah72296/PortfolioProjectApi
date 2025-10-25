using Microsoft.Extensions.DependencyInjection;
using PortfolioProject.core.Interfaces;
using PortfolioProject.Services.Implementation;
using PortfolioprojectApi.core.Abstract;
using PortfolioprojectApi.Core.Abstract;
using PortfolioprojectApi.Services.Implementation;

namespace PortfolioProject.Services
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddServiceRegistration(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IEmailServices, EmailServices>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAttachmentService, AttachmentService>();

            return services;
        }
    }
}
