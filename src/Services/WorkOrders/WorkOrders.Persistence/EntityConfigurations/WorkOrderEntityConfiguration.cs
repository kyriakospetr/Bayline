using Blocks.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkOrders.Domain.Entities;
using Blocks.Core.Constraints;
using Microsoft.EntityFrameworkCore;

namespace WorkOrders.Persistence.EntityConfigurations;

internal class WorkOrderEntityConfiguration : EntityConfiguration<WorkOrder>
{
    public override void Configure(EntityTypeBuilder<WorkOrder> builder)
    {
        base.Configure(builder);
        
        builder.Property(e => e.Title).HasMaxLength(MaxLength.C64).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(MaxLength.C256);

        builder.Property(e => e.Status).HasEnumConversion();
        
        builder.Property(e => e.VehicleId).IsRequired();
        builder.Property(e => e.CustomerId).IsRequired();
        
        builder.Property(e => e.OdometerKm).IsRequired();
        
        builder.HasMany(e => e.Lines)
            .WithOne()
            .HasForeignKey(l => l.WorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Metadata
            .FindNavigation(nameof(WorkOrder.Lines))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
        
        builder.Property(e => e.CreatedAtUtc).IsRequired();
        
        builder.Ignore(e => e.NetTotal);
        builder.Ignore(e => e.VatTotal);
        builder.Ignore(e => e.GrossTotal);

    }
}