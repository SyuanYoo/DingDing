using DingDing.Application.Interfaces;
using DingDing.Application.Services;
using DingDing.Infrastructure.Data;
using DingDing.Infrastructure.Repositories;
using DingDing.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DingDing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        DapperConfig.Configure();
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' not found.");

        services.AddSingleton(new DbConnectionFactory(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IGroupBuyRepository, GroupBuyRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IJwtService, JwtService>();

        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        services.AddScoped<GroupBuyService>();
        services.AddScoped<OrderService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<AdminService>();

        return services;
    }
}
