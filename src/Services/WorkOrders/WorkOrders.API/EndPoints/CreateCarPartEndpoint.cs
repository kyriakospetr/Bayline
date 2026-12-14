using Blocks.Core.Contracts;
using MediatR;
using WorkOrders.Application.Features.CreateCarPart;

namespace WorkOrders.API.EndPoints;

public static class CreateCarPartEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/car-parts",
                async (CreateCarPartCommand command, ISender sender, CancellationToken ct) =>
                {
                    var response = await sender.Send(command, ct);
                    return Results.Created($"/car-parts/{response.Id}", response);
                })
            .WithName("CreateCarPart")
            .WithTags("CarPart")
            .Produces<IdResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}