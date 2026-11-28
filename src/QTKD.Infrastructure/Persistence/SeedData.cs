using Microsoft.EntityFrameworkCore;
using QTKD.Domain.Entities;
using QTKD.Domain.Enums;

namespace QTKD.Infrastructure.Persistence;

/// <summary>
/// Dữ liệu mẫu tuần 05 (đưa vào migration bằng HasData):
/// 2 Customer, 1 Contract Draft (HD-2026-018), 1 PriceList có 2 PriceItem.
/// Dùng giá trị cố định để migration giống nhau trên mọi máy.
/// </summary>
internal static class SeedData
{
    private static readonly DateTime SeedTime = new(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Apply(ModelBuilder mb)
    {
        mb.Entity<Customer>().HasData(
            new Customer
            {
                Id = 1, Code = "KH-0001", Name = "Công ty TNHH Minh Phát", TaxCode = "0312345678",
                Address = "12 Nguyễn Văn Cừ, Quận 5, TP.HCM", Email = "lienhe@minhphat.example",
                Phone = "0281234567", Status = CustomerStatus.Active, CreatedAt = SeedTime
            },
            new Customer
            {
                Id = 2, Code = "KH-0002", Name = "Công ty CP Thương mại An Bình", TaxCode = "0109876543",
                Address = "45 Láng Hạ, Đống Đa, Hà Nội", Email = "info@anbinh.example",
                Phone = "0249876543", Status = CustomerStatus.Inactive, CreatedAt = SeedTime
            });

        mb.Entity<PriceList>().HasData(
            new PriceList
            {
                Id = 1, Name = "Bảng giá cơ bản 2026", EffectiveDate = new DateOnly(2026, 1, 1),
                ExpiryDate = new DateOnly(2026, 12, 31), IsActive = true
            });

        mb.Entity<PriceItem>().HasData(
            new PriceItem { Id = 1, PriceListId = 1, ServiceCode = "DV-HOST", ServiceName = "Dịch vụ lưu trữ máy chủ", Unit = "tháng", UnitPrice = 1_500_000m },
            new PriceItem { Id = 2, PriceListId = 1, ServiceCode = "DV-SUPPORT", ServiceName = "Hỗ trợ kỹ thuật", Unit = "giờ", UnitPrice = 350_000m });

        // Hợp đồng Draft cố ý còn thiếu EndDate/TotalValue để tuần 06 demo "gửi khi thiếu dữ liệu → thất bại".
        mb.Entity<Contract>().HasData(
            new Contract
            {
                Id = 1, ContractNo = "HD-2026-018", Title = "Hợp đồng dịch vụ lưu trữ và hỗ trợ kỹ thuật",
                CustomerId = 1, PriceListId = 1, StartDate = new DateOnly(2026, 12, 1), EndDate = null,
                TotalValue = null, Status = ContractStatus.Draft, CreatedAt = SeedTime
            });
    }
}
