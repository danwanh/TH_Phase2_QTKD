using Microsoft.AspNetCore.Mvc;
using QTKD.Application.Contracts;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/contracts")]
public class ContractsController(IContractQueryService contracts) : ControllerBase
{
    /// <summary>Chi tiết hợp đồng, kèm khách hàng và bảng giá áp dụng.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ContractDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var contract = await contracts.GetByIdAsync(id, ct);
        return contract is null
            ? Problem(statusCode: 404, title: "Contract not found", detail: $"Không tìm thấy hợp đồng id={id}.")
            : Ok(contract);
    }
}
