using Microsoft.EntityFrameworkCore;
using QTKD.Application.Contracts;
using QTKD.Application.Customers;
using QTKD.Application.Pricing;
using QTKD.Domain.Entities;
using QTKD.Infrastructure.Persistence;

namespace QTKD.Infrastructure.Queries;

public class CustomerQueryService(QtkdDbContext db) : ICustomerQueryService
{
    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken ct = default) =>
        await Project(db.Customers.AsNoTracking().OrderBy(c => c.Id)).ToListAsync(ct);

    public Task<CustomerDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Project(db.Customers.AsNoTracking().Where(c => c.Id == id)).FirstOrDefaultAsync(ct);

    private static IQueryable<CustomerDto> Project(IQueryable<Customer> q) =>
        q.Select(c => new CustomerDto(c.Id, c.Code, c.Name, c.TaxCode, c.Address, c.Email, c.Phone,
            c.Status.ToString(), c.CreatedAt));
}

public class ContractQueryService(QtkdDbContext db) : IContractQueryService
{
    public Task<ContractDetailDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Contracts.AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ContractDetailDto(
                c.Id, c.ContractNo, c.Title, c.Status.ToString(),
                c.StartDate, c.EndDate, c.TotalValue, c.Note,
                c.CreatedAt, c.UpdatedAt, c.SubmittedAt,
                new ContractCustomerDto(c.Customer!.Id, c.Customer.Code, c.Customer.Name, c.Customer.Status.ToString()),
                c.PriceList == null
                    ? null
                    : new ContractPriceListDto(c.PriceList.Id, c.PriceList.Name, c.PriceList.EffectiveDate)))
            .FirstOrDefaultAsync(ct);
}

public class PriceListQueryService(QtkdDbContext db) : IPriceListQueryService
{
    public async Task<IReadOnlyList<PriceListDto>> GetAllAsync(CancellationToken ct = default) =>
        await Project(db.PriceLists.AsNoTracking().OrderBy(p => p.Id)).ToListAsync(ct);

    public Task<PriceListDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Project(db.PriceLists.AsNoTracking().Where(p => p.Id == id)).FirstOrDefaultAsync(ct);

    private static IQueryable<PriceListDto> Project(IQueryable<PriceList> q) =>
        q.Select(p => new PriceListDto(p.Id, p.Name, p.EffectiveDate, p.ExpiryDate, p.IsActive,
            p.Items.OrderBy(i => i.ServiceCode)
                .Select(i => new PriceItemDto(i.Id, i.ServiceCode, i.ServiceName, i.Unit, i.UnitPrice))
                .ToList()));
}
