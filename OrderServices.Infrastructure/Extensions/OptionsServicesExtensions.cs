using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Infrastructure.AppDbContext;

namespace OrderService.Infrastructure.Extensions
{
    public static class OptionsServicesExtensions
    {
        public static IServiceCollection AddCustomOption(this IServiceCollection services, ConfigurationManager configuration)
        {
            services
                .AddDbContext<OrderDBContext>(option =>
                    option.UseSqlServer(configuration.GetConnectionString("ConnectionOrderBD")))
                .AddMemoryCache();
            return services;
        }
    }
}