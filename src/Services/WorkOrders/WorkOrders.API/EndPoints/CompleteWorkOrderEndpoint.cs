using MediatR;
using WorkOrders.Application.Features.CompleteWorkOrder;

namespace WorkOrders.API.EndPoints;

public static class CompleteWorkOrderEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/work-orders/{workOrderId:int}:complete",
                async (int workOrderId, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(new CompleteWorkOrderCommand(workOrderId), ct);
                    return Results.NoContent();
                })
            .WithName("CompleteWorkOrder")
            .WithTags("WorkOrder")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}