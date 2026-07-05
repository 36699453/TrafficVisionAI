using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrafficVisionAI.Application.Features.Authentication.Interfaces;
using TrafficVisionAI.Application.Interfaces.Repositories;
using TrafficVisionAI.Infrastructure.Persistence;
using TrafficVisionAI.Infrastructure.Repositories;
using TrafficVisionAI.Infrastructure.Services.Authentication;
using TrafficVisionAI.Application.Features.Cameras.Interfaces.Repositories;
using TrafficVisionAI.Application.Features.Cameras.Interfaces;
using TrafficVisionAI.Infrastructure.Services.Cameras;


namespace TrafficVisionAI.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICameraRepository, CameraRepository>();

        // Services
        // Services
services.AddScoped<IPasswordService, PasswordService>();
services.AddScoped<IJwtService, JwtService>();
services.AddScoped<IAuthService, AuthService>();
services.AddScoped<ICameraService, CameraService>();

        return services;
    }
}