namespace WorkOrders.Domain.Entities;

public sealed partial class Labor : WorkOrderLine
{
    private decimal _netTotal;

    public override decimal NetTotal => _netTotal;
}