namespace WorkOrders.Domain.Entities;

public sealed partial class PartLine : WorkOrderLine
{
    public int CarPartId { get; private init; }
    public int Quantity { get; private set; }
    public decimal UnitPriceNet { get; private set; }

    public override decimal NetTotal => Math.Round(Quantity * UnitPriceNet, 2);
}