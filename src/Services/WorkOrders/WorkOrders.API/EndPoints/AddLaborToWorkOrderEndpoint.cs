using MediatR;
using WorkOrders.Application.Features.AddLaborToWorkOrder;

namespace WorkOrders.API.EndPoints;

public static class AddLaborToWorkOrderEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/work-orders/{workOrderId:int}/labor-lines",
                async (int workOrderId, AddLaborToWorkOrderCommand command, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(command with { WorkOrderId = workOrderId }, ct);
                    return Results.NoContent();
                })
            .WithName("AddLaborToWorkOrder")
            .WithTags("WorkOrder")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}