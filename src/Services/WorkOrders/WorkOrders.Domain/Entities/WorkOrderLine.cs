namespace WorkOrders.Domain.Entities;

public abstract partial class WorkOrderLine
{
    public int Id { get; private init; }
    public int WorkOrderId { get; private init; }
    public string Title { get; private set; } = string.Empty;
    public decimal VatRate { get; private set; } 

    public abstract decimal NetTotal { get; }
    public decimal VatAmount => Math.Round(NetTotal * VatRate, 2);
    public decimal GrossTotal => NetTotal + VatAmount;
    
    // EF Discriminator
    public string TypeDiscriminator { get; init; } = null!;
}