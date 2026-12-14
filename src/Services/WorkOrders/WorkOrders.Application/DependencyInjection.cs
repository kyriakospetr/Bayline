using System.Reflection;
using Blocks.MediatR.Behaviors;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace WorkOrders.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services
            .AddValidatorsFromAssembly(assembly)
            .AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(assembly);
                config.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

        return services;
    }
}