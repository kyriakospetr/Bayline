// ReSharper disable once CheckNamespace
namespace WorkOrders.Domain.Entities;

public abstract partial class WorkOrderLine
{
    // EF Core
    protected WorkOrderLine() { } 

    protected WorkOrderLine(string title, decimal vatRate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (vatRate is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(vatRate));

        Title = title.Trim();
        VatRate = vatRate;
    }
}