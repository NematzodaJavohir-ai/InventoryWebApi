using System;
using Domain.Responses;
using Infrastructure.DTOs;

namespace Infrastructure.Interfaces;

public interface ISaleService
{
    Task<Result<List<SaleResponseDto>>> GetAllAsync();
    Task<Result<int>> CreateAsync(CreateSaleDto dto);

    //
    Task<Result<List<SaleByDateResponseDto>>> GetSalesByDateAsync(DateTime fromDate, DateTime toDate);
    Task<Result<List<TopProductResponseDto>>> GetTopProductsAsync();
}   
