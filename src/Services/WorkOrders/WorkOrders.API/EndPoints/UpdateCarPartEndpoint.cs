using MediatR;
using WorkOrders.Application.Features.UpdateCarPart;

namespace WorkOrders.API.EndPoints;

public static class UpdateCarPartEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPatch("/car-parts/{carPartId:int}",
                async (int carPartId, UpdateCarPartCommand command, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(command with { CarPartId = carPartId }, ct);
                    return Results.NoContent();
                })
            .WithName("UpdateCarPartDetails")
            .WithTags("CarPart")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}