using System;

namespace Infrastructure.DTOs;

public class DailyRevenueResponseDto
{
    public string Date { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
}
public class ProductStatisticsDto
{
    public int TotalProducts { get; set; }
    public decimal AveragePrice { get; set; }
    public int TotalSold { get; set; }
}

public class DashboardStatisticsDto
{
    public int TotalProducts { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalSales { get; set; }
}