using Microsoft.AspNetCore.Mvc;
using QTKD.Application.Pricing;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/pricelists")]
public class PriceListsController(IPriceListQueryService priceLists) : ControllerBase
{
    /// <summary>Danh sách bảng giá kèm các dòng giá.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PriceListDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await priceLists.GetAllAsync(ct));

    /// <summary>Chi tiết một bảng giá.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<PriceListDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var priceList = await priceLists.GetByIdAsync(id, ct);
        return priceList is null
            ? Problem(statusCode: 404, title: "PriceList not found", detail: $"Không tìm thấy bảng giá id={id}.")
            : Ok(priceList);
    }
}
