namespace WorkOrders.Domain.Entities;

public sealed partial class LaborLine : WorkOrderLine
{
    private decimal _netTotal;

    public override decimal NetTotal => _netTotal;
}