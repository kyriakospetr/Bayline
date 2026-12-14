using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.CompleteWorkOrder;

public sealed class CompleteWorkOrderCommandHandler(WorkOrderRepository workOrderRepository)
    : IRequestHandler<CompleteWorkOrderCommand>
{
    public async Task Handle(CompleteWorkOrderCommand request, CancellationToken ct)
    {
        var workOrder = await workOrderRepository.FindByIdOrThrowAsync(request.WorkOrderId, ct);

        workOrder.Complete();

        await workOrderRepository.SaveChangesAsync(ct);
    }
}