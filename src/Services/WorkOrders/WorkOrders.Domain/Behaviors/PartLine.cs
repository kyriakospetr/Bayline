// ReSharper disable once CheckNamespace
namespace WorkOrders.Domain.Entities;

public sealed partial class PartLine
{
    internal PartLine(string title, int carPartId, int quantity, decimal unitPriceNet, decimal vatRate = 0.24m)
        : base(title, vatRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(carPartId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfNegative(unitPriceNet);

        CarPartId = carPartId;
        Quantity = quantity;
        UnitPriceNet = unitPriceNet;
    }
}