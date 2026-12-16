using Blocks.Core.Constraints;
using Blocks.EntityFramework;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkOrders.Domain.Entities;

namespace WorkOrders.Persistence.EntityConfigurations;

internal class WorkOrderLineEntityConfiguration : EntityConfiguration<WorkOrderLine>
{
    public override void Configure(EntityTypeBuilder<WorkOrderLine> builder)
    {
        base.Configure(builder);

        builder.HasDiscriminator<string>("LineType")
            .HasValue<PartLine>(nameof(PartLine))
            .HasValue<LaborLine>(nameof(LaborLine));

        builder.Property<string>("LineType")
            .HasMaxLength(MaxLength.C32)
            .IsRequired();

        builder.Property(e => e.Title)
            .HasMaxLength(MaxLength.C64)
            .IsRequired();

        builder.Property(e => e.VatRate)
            .HasPrecision(5, 4);

        builder.Ignore(e => e.NetTotal);
        builder.Ignore(e => e.VatAmount);
        builder.Ignore(e => e.GrossTotal);
    }
}