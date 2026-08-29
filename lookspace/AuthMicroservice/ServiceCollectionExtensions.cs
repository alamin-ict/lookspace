using LookspaceMicroservice.Model;
using LookspaceMicroservice.Repository;
using LookspaceMicroservice.Service;
using Microsoft.AspNetCore.Identity;
using static LookspaceMicroservice.Service.IEmailService;

namespace LookspaceMicroservice
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            // Register the generic repository and the specific repository
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IJobRepository, JobRepository>();
            services.AddScoped<IApplicantRepository, ApplicantRepository>();
            // Add service registrations here
            //services.AddScoped<HttpClient, HttpClient>();
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IApplicantService, ApplicantService>();
            services.AddScoped<IJobService, JobService>();
            services.AddHttpClient();
            services.AddScoped<IEmailService, EmailService>();
            services.AddMemoryCache();

            return services;
        }
    }
}
