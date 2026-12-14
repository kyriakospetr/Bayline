using MediatR;
using WorkOrders.Application.Features.AssignMechanicWorkOrder;

namespace WorkOrders.API.EndPoints;

public static class AssignMechanicEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPatch("/work-orders/{workOrderId:int}/mechanic",
                async (int workOrderId, AssignMechanicCommand command, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(command with { WorkOrderId = workOrderId }, ct);
                    return Results.NoContent();
                })
            .WithName("AssignMechanic")
            .WithTags("WorkOrder")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}