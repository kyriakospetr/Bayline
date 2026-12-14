using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("WorkOrdersDb");

        services.AddDbContext<WorkOrdersDbContext>((sp, options) =>
        {
            options.UseNpgsql(connectionString);
        });
        services.AddScoped(typeof(Repository<>));
        services.AddScoped<WorkOrderRepository>();
        services.AddScoped<CarPartRepository>();
        
        return services;
    }
}