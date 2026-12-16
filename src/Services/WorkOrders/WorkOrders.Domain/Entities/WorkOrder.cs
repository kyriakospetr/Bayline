using WorkOrders.Domain.Enums;

namespace WorkOrders.Domain.Entities;

public partial class WorkOrder 
{
    public int Id { get; private init; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public WorkOrderStatus Status { get; private set; }
    
    public int VehicleId { get; private init; }
    public int CustomerId { get; private init; }
    public int? MechanicId { get; private set; }
    
    public int OdometerKm { get; private set; }
    
    private readonly List<WorkOrderLine> _lines = [];
    public IReadOnlyList<WorkOrderLine> Lines => _lines.AsReadOnly();
    public DateTime CreatedAtUtc { get; private init; }
    public DateTime? CompletedAtUtc { get; private set; }
    
}