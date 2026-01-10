using Microsoft.Extensions.DependencyInjection;
using OrderService.Domain.Finder;
using OrderService.Domain.Repository;
using OrderService.Infrastructure.Repository;
using OrderServices.Infrastructure.Finder;


namespace OrderServices.Infrastructure.Extensions
{
    public static class ExtensionsDependencyInjection
    {
        public static IServiceCollection AddCustomDependencyInjection(this IServiceCollection services)
        {
            services
                .AddScoped<IOrderRepository, OrderRepository>()
                .AddScoped<IOrderFinder, OrderFinder>();

            List<string> projectAssemblies
                = [
                    "OrderService.Api",
                    "OrderService.Application",
                    "OrderService.Domain",
                    "OrderService.Infrastructure"
                  ];
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            return services;
        }
    }
}