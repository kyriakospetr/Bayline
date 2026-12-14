using Blocks.Core.Contracts;
using MediatR;
using WorkOrders.Application.Features.CreateWorkOrder;

namespace WorkOrders.API.EndPoints;

public static class CreateWorkOrderEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/work-orders",
                async (CreateWorkOrderCommand command, ISender sender, CancellationToken ct) =>
                {
                    var response = await sender.Send(command, ct);
                    return Results.Created($"/work-orders/{response.Id}", response);
                })
            .WithName("CreateWorkOrder")
            .WithTags("WorkOrder")
            .Produces<IdResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);
    }
}