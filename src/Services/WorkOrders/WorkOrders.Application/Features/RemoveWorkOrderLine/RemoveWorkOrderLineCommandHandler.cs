using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.RemoveWorkOrderLine;

public sealed class RemoveWorkOrderLineCommandHandler(WorkOrderRepository workOrderRepository)
    : IRequestHandler<RemoveWorkOrderLineCommand>
{
    public async Task Handle(RemoveWorkOrderLineCommand request, CancellationToken ct)
    {
        var workOrder = await workOrderRepository.FindByIdOrThrowAsync(request.WorkOrderId, ct);

        workOrder.RemoveWorkOrderLine(request.WorkLineId);

        await workOrderRepository.SaveChangesAsync(ct);
    }
}