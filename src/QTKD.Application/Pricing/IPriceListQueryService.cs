namespace QTKD.Application.Pricing;

public interface IPriceListQueryService
{
    Task<IReadOnlyList<PriceListDto>> GetAllAsync(CancellationToken ct = default);
    Task<PriceListDto?> GetByIdAsync(int id, CancellationToken ct = default);
}
