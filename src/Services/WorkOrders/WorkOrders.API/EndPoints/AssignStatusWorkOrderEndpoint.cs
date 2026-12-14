using MediatR;
using WorkOrders.Application.Features.AssignStatusWorkOrder;

namespace WorkOrders.API.EndPoints;

public static class AssignStatusWorkOrderEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPatch("/work-orders/{workOrderId:int}/status",
                async (int workOrderId, AssignStatusWorkOrderCommand command, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(command with { WorkOrderId = workOrderId }, ct);
                    return Results.NoContent();
                })
            .WithName("AssignWorkOrderStatus")
            .WithTags("WorkOrder")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}