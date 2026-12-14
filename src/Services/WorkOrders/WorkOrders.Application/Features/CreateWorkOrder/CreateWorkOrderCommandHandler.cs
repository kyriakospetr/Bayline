using Blocks.Core.Contracts;
using MediatR;
using WorkOrders.Domain.Entities;
using WorkOrders.Persistence.Repositories;

namespace WorkOrders.Application.Features.CreateWorkOrder;

public sealed class CreateWorkOrderCommandHandler(WorkOrderRepository workOrderRepository)
    : IRequestHandler<CreateWorkOrderCommand, IdResponse>
{
    public async Task<IdResponse> Handle(CreateWorkOrderCommand request, CancellationToken ct)
    {
        var workOrder = WorkOrder.Create(
            request.Title,
            request.Description,
            request.VehicleId,
            request.CustomerId,
            request.Odometer,
            request.MechanicId);

        await workOrderRepository.AddAsync(workOrder);
        await workOrderRepository.SaveChangesAsync(ct);

        return new IdResponse(workOrder.Id);
    }
}