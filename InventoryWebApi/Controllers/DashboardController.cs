using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(IReportService reportService) : ControllerBase
{
    [HttpGet("statistics")] 
    public async Task<IActionResult> GetStatistics()
    {
        var result = await reportService.GetDashboardStatisticsAsync();
        return StatusCode(result.StatusCode, result);
    }
}