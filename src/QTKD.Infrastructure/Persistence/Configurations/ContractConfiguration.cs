using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QTKD.Domain.Entities;

namespace QTKD.Infrastructure.Persistence.Configurations;

public class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> b)
    {
        b.ToTable("contracts", t =>
            t.HasCheckConstraint("ck_contracts_dates", "end_date IS NULL OR start_date IS NULL OR end_date >= start_date"));
        b.HasKey(x => x.Id);
        b.Property(x => x.ContractNo).HasMaxLength(30).IsRequired();
        b.HasIndex(x => x.ContractNo).IsUnique();
        b.Property(x => x.Title).HasMaxLength(300);
        b.Property(x => x.TotalValue).HasPrecision(18, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
        b.Property(x => x.Note).HasMaxLength(1000);
        b.Property(x => x.CreatedAt).HasDefaultValueSql("now()");

        // Contract N–1 Customer: không cho xóa khách hàng đang có hợp đồng.
        b.HasOne(x => x.Customer)
            .WithMany(c => c.Contracts)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Contract N–1 PriceList (tùy chọn): không cho xóa bảng giá đang được hợp đồng dùng.
        b.HasOne(x => x.PriceList)
            .WithMany()
            .HasForeignKey(x => x.PriceListId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
