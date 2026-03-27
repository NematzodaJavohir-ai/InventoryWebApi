using System;
using Domain.Responses;
using Infrastructure.DTOs;

namespace Infrastructure.Interfaces;

public interface ISupplierService
{
   Task<Result<List<SupplierResponseDto>>> GetAllAsync();
    Task<Result<SupplierResponseDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateSupplierDto dto);
    Task<Result<bool>> UpdateAsync(UpdateSupplierDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    //////
    /// 
    Task<Result<List<SupplierWithProductsDto>>> GetSuppliersWithProductsAsync();
}
