using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.AddPartToWorkOrder;

public sealed class AddPartToWorkOrderCommandHandler(
    WorkOrderRepository workOrderRepository,
    CarPartRepository carPartRepository)
    : IRequestHandler<AddPartToWorkOrderCommand>
{
    public async Task Handle(AddPartToWorkOrderCommand request, CancellationToken ct)
    {
        var workOrder = await workOrderRepository.FindByIdOrThrowAsync(request.WorkOrderId, ct);
        var carPart = await carPartRepository.FindByIdOrThrowAsync(request.CarPartId, ct);

        workOrder.AddPart(carPart, request.Quantity, request.VatRate);

        await workOrderRepository.SaveChangesAsync(ct);
    }
}