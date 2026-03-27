using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InventoryWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(IReportService reportService) : ControllerBase
{
    [HttpGet("product-stats")] 
    public async Task<IActionResult> GetProductStats()
    {
        var result = await reportService.GetProductStatisticsAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("daily-revenue")] 
    public async Task<IActionResult> GetDailyRevenue()
    {
        var result = await reportService.GetDailyRevenueAsync();
        return StatusCode(result.StatusCode, result);
    }
}