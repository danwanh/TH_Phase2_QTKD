namespace QTKD.Application.Pricing;

public record PriceItemDto(int Id, string ServiceCode, string ServiceName, string Unit, decimal UnitPrice);

public record PriceListDto(
    int Id,
    string Name,
    DateOnly EffectiveDate,
    DateOnly? ExpiryDate,
    bool IsActive,
    IReadOnlyList<PriceItemDto> Items);
