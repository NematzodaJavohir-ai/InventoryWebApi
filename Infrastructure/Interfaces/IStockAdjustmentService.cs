using System;
using Domain.Responses;
using Infrastructure.DTOs;

namespace Infrastructure.Interfaces;

public interface IStockAdjustmentService
{
   Task<Result<List<StockAdjustmentResponseDto>>> GetAllAsync();
    Task<Result<int>> CreateAsync(CreateStockAdjustmentDto dto);
    //
    Task<Result<List<StockAdjustmentHistoryDto>>> GetHistoryByProductIdAsync(int productId);
}
