using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Arkitektur.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            // Repository servislerini burada ekleyin, örnek:
            // services.AddScoped<IMyRepository, MyRepository>();
            return services;
        }
    }
}