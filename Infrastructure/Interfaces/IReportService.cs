using System;
using Domain.Responses;
using Infrastructure.DTOs;

namespace Infrastructure.Interfaces;

public interface IReportService
{

     Task<Result<ProductStatisticsDto>> GetProductStatisticsAsync();
     Task<Result<List<DailyRevenueResponseDto>>> GetDailyRevenueAsync();
     Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync();
}
