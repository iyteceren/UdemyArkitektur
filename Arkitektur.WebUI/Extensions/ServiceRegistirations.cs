using Arkitektur.WebUI.Handlers;
using Arkitektur.WebUI.Options;
using Arkitektur.WebUI.Services.TokenServices;
using System.Security.Principal;

namespace Arkitektur.WebUI.Extensions
{
    public static class ServiceRegistirations
    {

        public static void AddServiceRegistirationsExt(this IServiceCollection services,IConfiguration configuration)
        {
            services.Configure<ApiOptions>(configuration.GetSection(nameof(ApiOptions)));
            // Add other service registrations here if needed
            services.AddScoped<TokenHandler>();

            services.AddScoped<ITokenService, TokenService>();
        }
    }
}
