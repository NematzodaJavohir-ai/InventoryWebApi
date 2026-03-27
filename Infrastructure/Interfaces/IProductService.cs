using System;
using Domain.Responses;
using Infrastructure.DTOs;

namespace Infrastructure.Interfaces;

public interface IProductService
{
  Task<Result<List<ProductResponseDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
    Task<Result<ProductResponseDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateProductDto dto);
    Task<Result<bool>> UpdateAsync(UpdateProductDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    //---
    Task<Result<List<LowStockProductResponseDto>>> GetLowStockProductsAsync();
     Task<Result<ProductFullDetailsDto>> GetProductDetailsAsync(int id);
}
