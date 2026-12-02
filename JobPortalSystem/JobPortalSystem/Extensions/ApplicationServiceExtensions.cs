using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.Authuser.Interfaces;
using JobPortalSystem.Domain.Services.Email.Interface;
using JobPortalSystem.Domain.Services.Login.Interfaces;


using JobPortalSystem.Domain.Services.SignUp.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace JobPortalSystem.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<JobPortalSystemWebApiContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"))
            );
            services.AddTransient<IEmailService, EmailService>();
            services.AddScoped<ILogin1Service, LoginService>();
            services.AddScoped<ILogin1Repository, LoginRepository>();
            services.AddScoped<ISignupRepository, SignUpRepository>();
            services.AddScoped<ISignUpService, SignUpService>();
            services.AddScoped<IAuthuserRepository, AuthuserRepository>();
            services.AddScoped<IAuthuserService, AuthuserService>();



            services.AddHttpContextAccessor();

            return services;
        }
    }
}
