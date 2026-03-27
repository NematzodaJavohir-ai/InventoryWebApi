using Infrastructure.DTOs;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController(ISaleService saleService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await saleService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSaleDto dto)
    {
        var result = await saleService.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    //
    [HttpGet("by-date")] 
    public async Task<IActionResult> GetByDate([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        var result = await saleService.GetSalesByDateAsync(fromDate, toDate);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("top-products")] 
public async Task<IActionResult> GetTopProducts()
{
    var result = await saleService.GetTopProductsAsync();
    return StatusCode(result.StatusCode, result);
}
}
