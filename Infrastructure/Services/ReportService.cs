using System;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.DTOs;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class ReportService(DataContext context):IReportService
{

    public async Task<Result<ProductStatisticsDto>> GetProductStatisticsAsync()
    {
        var totalProducts = await context.Products.CountAsync();

       
        var averagePrice = totalProducts > 0 
            ? await context.Products.AverageAsync(p => p.Price) 
            : 0;

        var totalSold = await context.Sales.SumAsync(s => s.QuantitySold);

        var stats = new ProductStatisticsDto
        {
            TotalProducts = totalProducts,
            AveragePrice = Math.Round(averagePrice, 2), 
            TotalSold = totalSold
        };

        return Result<ProductStatisticsDto>.Success(stats);
    }
public async Task<Result<List<DailyRevenueResponseDto>>> GetDailyRevenueAsync()
{
    var sevenDaysAgo = DateTime.UtcNow.Date.AddDays(-7);

    var report = await context.Sales
        .Where(s => s.SaleDate >= sevenDaysAgo)
        .Include(s => s.Product) 
        .ToListAsync(); 

    var result = report
        .GroupBy(s => s.SaleDate.ToString("yyyy-MM-dd"))
        .Select(group => new DailyRevenueResponseDto
        {
            Date = group.Key,
            Revenue = group.Sum(s => s.QuantitySold * s.Product.Price)
        })
        .OrderBy(r => r.Date)
        .ToList();

    return Result<List<DailyRevenueResponseDto>>.Success(result);
}
public async Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync()
{
    
    var totalProducts = await context.Products.CountAsync();


    var totalSales = await context.Sales.CountAsync();

  
    var totalRevenue = await context.Sales
        .SumAsync(s => s.QuantitySold * s.Product.Price);

    var stats = new DashboardStatisticsDto
    {
        TotalProducts = totalProducts,
        TotalRevenue = totalRevenue,
        TotalSales = totalSales
    };

    return Result<DashboardStatisticsDto>.Success(stats);
}
}
