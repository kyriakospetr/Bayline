using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.ActivateCarPart;

public class ActivateCarPartCommandHandler(CarPartRepository carPartRepository) 
    : IRequestHandler<ActivateCarPartCommand>
{
    public async Task Handle(ActivateCarPartCommand request, CancellationToken ct)
    {
        var carPart = await carPartRepository.FindByIdOrThrowAsync(request.CarPartId, ct);
        carPart.Activate();
        await carPartRepository.SaveChangesAsync(ct);
    }
}