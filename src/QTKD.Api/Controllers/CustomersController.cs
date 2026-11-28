using Microsoft.AspNetCore.Mvc;
using QTKD.Application.Customers;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController(ICustomerQueryService customers) : ControllerBase
{
    /// <summary>Danh sách khách hàng.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CustomerDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await customers.GetAllAsync(ct));

    /// <summary>Chi tiết một khách hàng.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<CustomerDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var customer = await customers.GetByIdAsync(id, ct);
        return customer is null
            ? Problem(statusCode: 404, title: "Customer not found", detail: $"Không tìm thấy khách hàng id={id}.")
            : Ok(customer);
    }
}
