using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.AddLaborToWorkOrder;

public sealed class AddLaborToWorkOrderCommandHandler(WorkOrderRepository workOrderRepository)
    : IRequestHandler<AddLaborToWorkOrderCommand>
{
    public async Task Handle(AddLaborToWorkOrderCommand request, CancellationToken ct)
    {
        var workOrder = await workOrderRepository.FindByIdOrThrowAsync(request.WorkOrderId, ct);

        workOrder.AddLabor(request.Title, request.NetTotal, request.VatRate);

        await workOrderRepository.SaveChangesAsync(ct);
    }
}