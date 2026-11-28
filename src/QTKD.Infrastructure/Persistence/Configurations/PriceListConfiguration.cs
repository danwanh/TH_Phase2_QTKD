using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QTKD.Domain.Entities;

namespace QTKD.Infrastructure.Persistence.Configurations;

public class PriceListConfiguration : IEntityTypeConfiguration<PriceList>
{
    public void Configure(EntityTypeBuilder<PriceList> b)
    {
        b.ToTable("price_lists");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();

        // PriceList 1–N PriceItem: xóa bảng giá thì xóa các dòng giá của nó.
        b.HasMany(x => x.Items)
            .WithOne(i => i.PriceList)
            .HasForeignKey(i => i.PriceListId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class PriceItemConfiguration : IEntityTypeConfiguration<PriceItem>
{
    public void Configure(EntityTypeBuilder<PriceItem> b)
    {
        b.ToTable("price_items", t =>
            t.HasCheckConstraint("ck_price_items_unit_price", "unit_price >= 0"));
        b.HasKey(x => x.Id);
        b.Property(x => x.ServiceCode).HasMaxLength(30).IsRequired();
        b.Property(x => x.ServiceName).HasMaxLength(200).IsRequired();
        b.Property(x => x.Unit).HasMaxLength(30).IsRequired();
        b.Property(x => x.UnitPrice).HasPrecision(18, 2);
        // Một mã dịch vụ chỉ xuất hiện một lần trong một bảng giá.
        b.HasIndex(x => new { x.PriceListId, x.ServiceCode }).IsUnique();
    }
}
