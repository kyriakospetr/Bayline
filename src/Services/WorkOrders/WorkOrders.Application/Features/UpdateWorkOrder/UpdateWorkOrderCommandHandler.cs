using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.UpdateWorkOrder;

public sealed class UpdateWorkOrderDetailsCommandHandler(WorkOrderRepository workOrderRepository)
    : IRequestHandler<UpdateWorkOrderCommand>
{
    public async Task Handle(UpdateWorkOrderCommand request, CancellationToken ct)
    {
        var workOrder = await workOrderRepository.FindByIdOrThrowAsync(request.WorkOrderId, ct);

        workOrder.Update(request.Title, request.Description);

        await workOrderRepository.SaveChangesAsync(ct);
    }
}