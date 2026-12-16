using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<WorkOrdersDbContext>((provider, options) =>
        {

        });
        services.AddScoped(typeof(Repository<>));
        services.AddScoped(typeof(WordOrderRepository));
        
        
        return services;
    }
}