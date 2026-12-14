using MediatR;
using WorkOrders.Application.Features.UpdateWorkOrder;

namespace WorkOrders.API.EndPoints;

public static class UpdateWorkOrderEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPatch("/work-orders/{workOrderId:int}",
                async (int workOrderId, UpdateWorkOrderCommand command, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(command with { WorkOrderId = workOrderId }, ct);
                    return Results.NoContent();
                })
            .WithName("UpdateWorkOrder")
            .WithTags("WorkOrder")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}