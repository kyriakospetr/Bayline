using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.AssignStatusWorkOrder;

public sealed class AssignStatusWorkOrderCommandHandler(WorkOrderRepository workOrderRepository) 
    : IRequestHandler<AssignStatusWorkOrderCommand>
{
    public async Task Handle(AssignStatusWorkOrderCommand request, CancellationToken ct)
    {
        var workOrder = await workOrderRepository.FindByIdOrThrowAsync(request.WorkOrderId, ct);
        
        workOrder.AssignStatus(request.Status);

        await workOrderRepository.SaveChangesAsync(ct);
        
    }
}