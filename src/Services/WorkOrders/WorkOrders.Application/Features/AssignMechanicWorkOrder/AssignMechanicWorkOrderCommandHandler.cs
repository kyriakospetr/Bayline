using Blocks.EntityFramework;
using MediatR;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.AssignMechanicWorkOrder;

public sealed class AssignMechanicWorkOrderCommandHandler(WorkOrderRepository workOrderRepository) 
    : IRequestHandler<AssignMechanicCommand>
{
    public async Task Handle(AssignMechanicCommand request, CancellationToken ct)
    {
        var workOrder = await workOrderRepository.FindByIdOrThrowAsync(request.WorkOrderId, ct);
        
        workOrder.AssignMechanic(request.MechanicId);

        await workOrderRepository.SaveChangesAsync(ct);
        
    }
}