using AuthService.Application.Interfaces;
using AuthService.Application.Mappings;
using AuthService.Application.Services;
using AuthService.Domain.Interfaces;
using AuthService.Infrastructure.Persistence;
using AuthService.Infrastructure.Persistence.Repositories;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService.Infrastructure
{
    public class ServiceRegistration
    {
        public static void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DbConnection");

            services.AddDbContext<AuthServiceContext>(options =>
                options.UseSqlServer(connectionString));

            //Repositories
            services.AddScoped<IUserRepository, UserRepository>();

            //Services
            services.AddScoped<IUserAppService, UserAppService>();

            //mapser
            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(typeof(AuthRegister).Assembly);
            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();

        }

    }
}
