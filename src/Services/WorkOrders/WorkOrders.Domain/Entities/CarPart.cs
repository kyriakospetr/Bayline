namespace WorkOrders.Domain.Entities;

public sealed partial class CarPart
{
    public int Id { get; private init; }
    public string PartNumber { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Brand { get; private set; }
    
    public decimal UnitPriceNet { get; private set; }
    
    public int StockQuantity { get; private set; }
    public int MinimumStockThreshold { get; private set; }
    public bool IsActive { get; private set; }
    
    public bool IsLowStock => IsActive && StockQuantity <= MinimumStockThreshold;
}