using Blocks.Domain;

// ReSharper disable once CheckNamespace
namespace WorkOrders.Domain.Entities;

public sealed partial class CarPart
{
    public static CarPart Create(string partNumber, string name, decimal unitPriceNet, int initialStock = 0,
        int minimumStockThreshold = 0, string? brand = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(partNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(unitPriceNet);
        ArgumentOutOfRangeException.ThrowIfNegative(initialStock);
        ArgumentOutOfRangeException.ThrowIfNegative(minimumStockThreshold);
        
        return new CarPart
        {
            PartNumber = partNumber.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Brand = brand?.Trim(),
            UnitPriceNet = unitPriceNet,
            StockQuantity = initialStock,
            MinimumStockThreshold = minimumStockThreshold,
            IsActive = true
        };
    }

    public void ReduceStock(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (!IsActive)
            throw new DomainException($"Cannot use inactive part '{PartNumber}'.");

        AdjustStock(-quantity);
    }

    public void IncreaseStock(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        AdjustStock(quantity);
    }
    
    public void UpdateDetails(string name, string? brand, int minimumStockThreshold)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(minimumStockThreshold);

        Name = name.Trim();
        Brand = string.IsNullOrWhiteSpace(brand) ? null : brand.Trim();
        MinimumStockThreshold = minimumStockThreshold;
    }
    
    public void ChangeUnitPrice(decimal newUnitPriceNet)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(newUnitPriceNet);

        if (UnitPriceNet == newUnitPriceNet)
            return;

        UnitPriceNet = newUnitPriceNet;
    }
    
    private void AdjustStock(int delta)
    {
        if (delta == 0)
            return;

        if (StockQuantity + delta < 0)
            throw new DomainException($"Insufficient stock for part '{PartNumber}'. Available: {StockQuantity}.");

        StockQuantity += delta;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}