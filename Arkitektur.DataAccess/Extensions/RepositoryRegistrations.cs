using Arkitektur.DataAccess.Interceptors;
using Arkitektur.DataAccess.Repositories;
using Arkitektur.DataAccess.UOW;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Arkitektur.Entity.Entitites; // Bu satırı ekleyin

namespace Arkitektur.DataAccess.Extensions
{
    public static class RepositoryRegistrations
    {
        public static IServiceCollection AddRepositories(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<AuditDbContextInterceptor>();

            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.AddInterceptors(
                    sp.GetRequiredService<AuditDbContextInterceptor>());

                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddIdentity<AppUser,AppRole>(options=>
            {
                options.User.RequireUniqueEmail=true;

            }).AddEntityFrameworkStores<AppDbContext>();




            services.Scan(opt =>
                opt.FromAssemblyOf<DataAccessAssembly>()
                .AddClasses(x => x.Where(t => t.Name.EndsWith("Repository")))
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
