using QTKD.Domain.Enums;

namespace QTKD.Domain.Entities;

public class Contract
{
    public int Id { get; set; }
    public string ContractNo { get; set; } = string.Empty;
    public string? Title { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public int? PriceListId { get; set; }
    public PriceList? PriceList { get; set; }

    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public decimal? TotalValue { get; set; }
    public ContractStatus Status { get; set; } = ContractStatus.Draft;
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
}
