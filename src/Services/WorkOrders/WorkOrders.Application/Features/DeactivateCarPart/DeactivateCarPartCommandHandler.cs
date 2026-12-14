using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.DeactivateCarPart;

public sealed class DeactivateCarPartCommandHandler(CarPartRepository carPartRepository)
    : IRequestHandler<DeactivateCarPartCommand>
{
    public async Task Handle(DeactivateCarPartCommand request, CancellationToken ct)
    {
        var carPart = await carPartRepository.FindByIdOrThrowAsync(request.CarPartId, ct);
        carPart.Deactivate();
        await carPartRepository.SaveChangesAsync(ct);
    }
}