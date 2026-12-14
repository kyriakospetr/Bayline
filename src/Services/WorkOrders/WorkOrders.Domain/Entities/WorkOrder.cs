using Blocks.Domain;
using WorkOrders.Domain.Enums;

namespace WorkOrders.Domain.Entities;

public partial class WorkOrder : EntityBase
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public WorkOrderStatus Status { get; private set; }
    
    public int VehicleId { get; private init; }
    public int CustomerId { get; private init; }
    public int? MechanicId { get; private set; }
    
    public int OdometerKm { get; private init; }
    
    private readonly List<WorkOrderLine> _lines = [];
    public IReadOnlyList<WorkOrderLine> Lines => _lines.AsReadOnly();
    public DateTime CreatedAtUtc { get; private init; }
    public DateTime? CompletedAtUtc { get; private set; }
    
    public decimal NetTotal => _lines.Sum(l => l.NetTotal);
    public decimal VatTotal => _lines.Sum(l => l.VatAmount);
    public decimal GrossTotal => _lines.Sum(l => l.GrossTotal);
    
}