using MediatR;
using WorkOrders.Application.Features.ActivateCarPart;

namespace WorkOrders.API.EndPoints;

public static class ActivateCarPartEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/car-parts/{carPartId:int}:activate",
                async (int carPartId, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(new ActivateCarPartCommand(carPartId), ct);
                    return Results.NoContent();
                })
            .WithName("ActivateCarPart")
            .WithTags("CarPart")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}