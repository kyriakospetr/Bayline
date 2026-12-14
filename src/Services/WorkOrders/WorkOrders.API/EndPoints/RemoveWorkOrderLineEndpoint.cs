using MediatR;
using WorkOrders.Application.Features.RemoveWorkOrderLine;

namespace WorkOrders.API.EndPoints;

public static class RemoveWorkOrderLineEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapDelete("/work-orders/{workOrderId:int}/lines/{workLineId:int}",
                async (int workOrderId, int workLineId, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(new RemoveWorkOrderLineCommand(workOrderId, workLineId), ct);
                    return Results.NoContent();
                })
            .WithName("RemoveWorkOrderLine")
            .WithTags("WorkOrder")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}