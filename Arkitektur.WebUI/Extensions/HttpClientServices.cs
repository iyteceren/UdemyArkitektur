using Arkitektur.WebUI.Options;
using Arkitektur.WebUI.Services.AboutServices;
using Arkitektur.WebUI.Services.AppointmentServices;
using Arkitektur.WebUI.Services.BannerServices;
using Arkitektur.WebUI.Services.CategoryServices;
using Arkitektur.WebUI.Services.ChooseServices;
using Arkitektur.WebUI.Services.ContactService;
using Arkitektur.WebUI.Services.FileServices;
using Arkitektur.WebUI.Services.ProjectServices;
using Arkitektur.WebUI.Services.UserServices;

namespace Arkitektur.WebUI.Extensions
{
    public static class HttpClientServices
    {
        public static void AddHttpClientServices(this IServiceCollection services, IConfiguration configuration)
        {
            var apiOptions = configuration.GetSection(nameof(ApiOptions)).Get<ApiOptions>();
            services.AddHttpClient<ICategoryService, CategoryService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);

            });
            services.AddHttpClient<IProjectService, ProjectService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });
            services.AddHttpClient<IAboutApiService, AboutApiService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });
            services.AddHttpClient<IFileService, FileService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });
            services.AddHttpClient<IBannerService, BannerService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });
            services.AddHttpClient<IAppointmentService, AppointmentService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });
            services.AddHttpClient<IChooseService, ChooseService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });
            services.AddHttpClient<IContactService, ContactService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });
            services.AddHttpClient<IUserService, UserService>(options =>
            {
                options.BaseAddress = new Uri(apiOptions.BaseUrl);
            });
        }
    }
}
