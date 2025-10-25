using Microsoft.Extensions.DependencyInjection;
using PortfolioprojectApi.Core.UnitOfWork;
using PortfolioprojectApi.Infrastructure.Implementation;
using PortfolioprojectApi.Infrastructure.Persistence;
using PortfolioprojectApi.Services.Abstract;

namespace PortfolioProject.Infrastructure
{

    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }
    }
}
