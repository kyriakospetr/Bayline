using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.AdjustCarPartStock;

public class AdjustCarPartStockCommandHandler(CarPartRepository carPartRepository)
    : IRequestHandler<AdjustCarPartStockCommand> 
{
    public async Task Handle(AdjustCarPartStockCommand request, CancellationToken ct)
    {
        var carPart = await carPartRepository.FindByIdOrThrowAsync(request.CarPartId, ct);
        
        carPart.AdjustStock(request.StockQuantity);
        
        await carPartRepository.SaveChangesAsync(ct);
    }
}