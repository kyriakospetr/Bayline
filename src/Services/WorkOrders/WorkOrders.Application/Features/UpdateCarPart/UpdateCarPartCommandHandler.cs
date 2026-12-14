using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.UpdateCarPart;

public sealed class UpdateCarPartCommandHandler(CarPartRepository carPartRepository)
    : IRequestHandler<UpdateCarPartCommand>
{
    public async Task Handle(UpdateCarPartCommand request, CancellationToken ct)
    {
        var carPart = await carPartRepository.FindByIdOrThrowAsync(request.CarPartId, ct);
        
        carPart.Update(request.Name, request.Brand, request.MinimumStockThreshold);
        
        await carPartRepository.SaveChangesAsync(ct);
    }
}