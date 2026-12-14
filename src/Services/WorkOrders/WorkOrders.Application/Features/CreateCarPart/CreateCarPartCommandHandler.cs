using Blocks.Core.Contracts;
using MediatR;
using WorkOrders.Domain.Entities;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.CreateCarPart;

public sealed class CreateCarPartCommandHandler(CarPartRepository carPartRepository) 
    : IRequestHandler<CreateCarPartCommand, IdResponse>
{
    public async Task<IdResponse> Handle(CreateCarPartCommand request, CancellationToken ct)
    {
        var carPart = CarPart.Create(
            request.PartNumber,
            request.Name,
            request.UnitPriceNet,
            request.StockQuantity,
            request.MinimumStockThreshold,
            request.Brand);

        await carPartRepository.AddAsync(carPart);
        await carPartRepository.SaveChangesAsync(ct);

        return new IdResponse(carPart.Id);
    }
}