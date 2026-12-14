using Blocks.Domain;

// ReSharper disable once CheckNamespace
namespace WorkOrders.Domain.Entities;

public sealed partial class CarPart
{
    public static CarPart Create(string partNumber, string name, decimal unitPriceNet, int stockQuantity = 0,
        int minimumStockThreshold = 0, string? brand = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(partNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(unitPriceNet);
        ArgumentOutOfRangeException.ThrowIfNegative(stockQuantity);
        ArgumentOutOfRangeException.ThrowIfNegative(minimumStockThreshold);
        
        return new CarPart
        {
            PartNumber = partNumber.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Brand = brand?.Trim(),
            UnitPriceNet = unitPriceNet,
            StockQuantity = stockQuantity,
            MinimumStockThreshold = minimumStockThreshold,
            IsActive = true
        };
    }
    
    public void Update(string name, string? brand, int minimumStockThreshold)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(minimumStockThreshold);

        Name = name.Trim();
        Brand = string.IsNullOrWhiteSpace(brand) ? null : brand.Trim();
        MinimumStockThreshold = minimumStockThreshold;
    }
    
    public void UpdateUnitPrice(decimal newUnitPriceNet)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(newUnitPriceNet);

        if (UnitPriceNet == newUnitPriceNet)
            return;

        UnitPriceNet = newUnitPriceNet;
    }
    
    public void AdjustStock(int stockQuantity)
    {
        if (stockQuantity == 0)
            return;

        if (StockQuantity + stockQuantity < 0)
            throw new DomainException($"Insufficient stock for part '{PartNumber}'. Available: {StockQuantity}.");

        StockQuantity += stockQuantity;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}