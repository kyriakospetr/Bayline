using Blocks.Domain;
using WorkOrders.Domain.Enums;

// ReSharper disable once CheckNamespace
namespace WorkOrders.Domain.Entities;

public partial class WorkOrder
{
    // EF Core
    private WorkOrder() {}

    public static WorkOrder Create(string title, string? description, int vehicleId, int customerId, int odometerKm,
        int? mechanicId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vehicleId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);
        ArgumentOutOfRangeException.ThrowIfNegative(odometerKm);

        if (mechanicId.HasValue)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mechanicId.Value);
        }

        return new WorkOrder
        {
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Status = WorkOrderStatus.Pending,
            VehicleId = vehicleId,
            CustomerId = customerId,
            MechanicId = mechanicId,
            OdometerKm = odometerKm,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void AssignStatus(WorkOrderStatus newStatus)
    {
        EnsureNotClosed();

        if (newStatus == Status)
            return;

        if (newStatus == WorkOrderStatus.Completed)
            throw new DomainException("Use Complete() to mark a work order as completed.");

        if (newStatus == WorkOrderStatus.InProgress && MechanicId is null)
            throw new DomainException("Cannot start work without an assigned mechanic.");

        Status = newStatus;
    }

    public void Complete()
    {
        EnsureNotClosed();

        if (MechanicId is null)
            throw new DomainException("Cannot complete a work order without an assigned mechanic.");

        Status = WorkOrderStatus.Completed;
        CompletedAtUtc = DateTime.UtcNow;
    }
    
    public void AddPart(CarPart part, int quantity, decimal vatRate = 0.24m)
    {
        EnsureNotClosed();

        var partLine = new PartLine(part.Name, part.Id, quantity, part.UnitPriceNet, vatRate);
        _lines.Add(partLine); 
    }
    
    public void AddLabor(string title, decimal netTotal, decimal vatRate = 0.24m)
    {
        EnsureNotClosed();

        var laborLine = new LaborLine(title, netTotal, vatRate);
        _lines.Add(laborLine); 
    }
    
    public void RemoveLine(int lineId)
    {
        EnsureNotClosed();

        var line = _lines.FirstOrDefault(x => x.Id == lineId)
                   ?? throw new DomainException($"Line with ID {lineId} was not found.");

        _lines.Remove(line);
    }
    
    public void UpdateDetails(string title, string? description)
    {
        EnsureNotClosed();
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
    }
    
    public void AssignMechanic(int mechanicId)
    {
        EnsureNotClosed();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mechanicId);

        if (MechanicId == mechanicId)
            return;

        MechanicId = mechanicId;
    }

    private void EnsureNotClosed()
    {
        if (Status is WorkOrderStatus.Cancelled or WorkOrderStatus.Completed)
        {
            throw new DomainException($"Cannot assign work status to a {Status.ToString().ToLowerInvariant()} work order.");
        }
    }
}