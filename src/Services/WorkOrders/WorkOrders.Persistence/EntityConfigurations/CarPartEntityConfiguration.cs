using Blocks.Core.Constraints;
using Blocks.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkOrders.Domain.Entities;

namespace WorkOrders.Persistence.EntityConfigurations;

internal class CarPartEntityConfiguration : EntityConfiguration<CarPart>
{
    public override void Configure(EntityTypeBuilder<CarPart> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.PartNumber)
            .HasMaxLength(MaxLength.C32)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(MaxLength.C32)
            .IsRequired();

        builder.Property(x => x.UnitPriceNet)
            .HasPrecision(18, 2);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_CarParts_MinimumStockThreshold_NonNegative", "\"MinimumStockThreshold\" >= 0");
            t.HasCheckConstraint("CK_CarParts_StockQuantity_NonNegative", "\"StockQuantity\" >= 0");
            t.HasCheckConstraint("CK_CarParts_UnitPriceNet_NonNegative", "\"UnitPriceNet\" >= 0");
        });
        
        builder.Property(x => x.Brand)
            .HasMaxLength(MaxLength.C16);

        builder.Ignore(e => e.IsLowStock);
    }
}