using MediatR;
using WorkOrders.Application.Features.AdjustCarPartStock;

namespace WorkOrders.API.EndPoints;

public static class AdjustCarPartStockEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/car-parts/{carPartId:int}:adjust-stock",
                async (int carPartId, AdjustCarPartStockCommand command, ISender sender, CancellationToken ct) =>
                {
                    await sender.Send(command with { CarPartId = carPartId }, ct);
                    return Results.NoContent();
                })
            .WithName("AdjustCarPartStock")
            .WithTags("CarPart")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}