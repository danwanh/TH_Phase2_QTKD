namespace QTKD.Application.Customers;

public record CustomerDto(
    int Id,
    string Code,
    string Name,
    string? TaxCode,
    string? Address,
    string? Email,
    string? Phone,
    string Status,
    DateTime CreatedAt);
