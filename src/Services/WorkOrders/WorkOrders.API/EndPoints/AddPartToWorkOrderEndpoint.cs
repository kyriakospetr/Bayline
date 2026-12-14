using MediatR;
using WorkOrders.Application.Features.AddPartToWorkOrder;

namespace WorkOrders.API.EndPoints;

public static class AddPartToWorkOrderEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/work-orders/{workOrderId:int}/part-lines",
                async (int workOrderId, AddPartToWorkOrderCommand command, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(command with { WorkOrderId = workOrderId }, ct);
                    return Results.NoContent();
                })
            .WithName("AddPartToWorkOrder")
            .WithTags("WorkOrder")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}