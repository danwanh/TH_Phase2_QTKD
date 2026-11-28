namespace QTKD.Application.Contracts;

public record ContractCustomerDto(int Id, string Code, string Name, string Status);

public record ContractPriceListDto(int Id, string Name, DateOnly EffectiveDate);

public record ContractDetailDto(
    int Id,
    string ContractNo,
    string? Title,
    string Status,
    DateOnly? StartDate,
    DateOnly? EndDate,
    decimal? TotalValue,
    string? Note,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? SubmittedAt,
    ContractCustomerDto Customer,
    ContractPriceListDto? PriceList);
