using MediatR;
using WorkOrders.Application.Features.DeactivateCarPart;

namespace WorkOrders.API.EndPoints;

public static class DeactivateCarPartEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/car-parts/{carPartId:int}:deactivate",
                async (int carPartId, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(new DeactivateCarPartCommand(carPartId), ct);
                    return Results.NoContent();
                })
            .WithName("DeactivateCarPart")
            .WithTags("CarPart")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}