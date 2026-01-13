using Amazon.Runtime;
using Amazon.S3;
using Arkitektur.Business.Options;
using Arkitektur.Business.Services.AboutServices;
using Arkitektur.Business.Services.AppointmentServices;
using Arkitektur.Business.Services.BannerServices;
using Arkitektur.Business.Services.CategoryServices;
using Arkitektur.Business.Services.ChooseServices;
using Arkitektur.Business.Services.ContactServices;
using Arkitektur.Business.Services.FeatureServices;
using Arkitektur.Business.Services.JwtServices;
using Arkitektur.Business.Services.ProjectServices;
using Arkitektur.Business.Services.RoleAssignServices;
using Arkitektur.Business.Services.RoleServices;
using Arkitektur.Business.Services.UserServices;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;
using System.Reflection;
using Arkitektur.Business.Validators;

namespace Arkitektur.Business.Extensions
{
    public static class ServiceRegistrations
    {
        public static IServiceCollection AddServicesExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IAboutService, AboutService>();
            services.AddScoped<IBannerService, BannerService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IChooseService, ChooseService>();
            services.AddScoped<IFeatureService, FeatureService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleAssignService, RoleAssignService>();
            services.AddScoped<IJwtService, JwtService>();

            // Validator'ları içeren assembly'yi açıkça belirtmek daha güvenlidir
           services.AddValidatorsFromAssemblyContaining<AboutValidator>();

            var awsOptions = configuration.GetAWSOptions();
            awsOptions.Region = Amazon.RegionEndpoint.USEast1;
            awsOptions.Credentials = new BasicAWSCredentials(
                configuration["AWS:AccessKey"],
                configuration["AWS:SecretKey"]
                );
            services.AddDefaultAWSOptions(awsOptions);
            services.AddAWSService<IAmazonS3>();

            var tokenOptions = configuration.GetSection(nameof(JwtTokenOptions)).Get<JwtTokenOptions>();
            services.Configure<JwtTokenOptions>(configuration.GetSection(nameof(JwtTokenOptions)));

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = tokenOptions.Issuer,
                    ValidAudience = tokenOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.Key)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            return services;
        }
    }
}
