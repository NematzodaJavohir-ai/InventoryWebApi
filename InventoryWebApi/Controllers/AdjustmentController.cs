using Infrastructure.DTOs;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockAdjustmentsController(IStockAdjustmentService adjustmentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await adjustmentService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateStockAdjustmentDto dto)
    {
        var result = await adjustmentService.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    //
    [HttpGet("history")] 
    public async Task<IActionResult> GetHistory([FromQuery] int productId)
    {
        var result = await adjustmentService.GetHistoryByProductIdAsync(productId);
        return StatusCode(result.StatusCode, result);
    }
}