using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.UpdateCarPartUnitPrice;

public class UpdateCarPartUnitPriceCommandHandler(CarPartRepository carPartRepository) 
    : IRequestHandler<UpdateCarPartUnitPriceCommand>
{
    public async Task Handle(UpdateCarPartUnitPriceCommand request, CancellationToken ct)
    {
        var carPart = await carPartRepository.FindByIdOrThrowAsync(request.CarPartId, ct);
        
        carPart.UpdateUnitPrice(request.UnitPriceNet);
        
        await carPartRepository.SaveChangesAsync(ct);
    }
}