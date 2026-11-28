namespace QTKD.Application.Contracts;

public interface IContractQueryService
{
    Task<ContractDetailDto?> GetByIdAsync(int id, CancellationToken ct = default);
}
