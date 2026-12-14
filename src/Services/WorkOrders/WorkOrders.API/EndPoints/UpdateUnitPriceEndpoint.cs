using MediatR;
using WorkOrders.Application.Features.UpdateCarPartUnitPrice;

namespace WorkOrders.API.EndPoints;

public static class UpdateUnitPriceEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPatch("/car-parts/{carPartId:int}/price",
                async (int carPartId, UpdateCarPartUnitPriceCommand command, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(command with { CarPartId = carPartId }, ct);
                    return Results.NoContent();
                })
            .WithName("ChangeUnitPrice")
            .WithTags("CarPart")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}