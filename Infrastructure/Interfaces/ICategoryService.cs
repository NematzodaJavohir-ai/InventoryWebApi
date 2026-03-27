using System;
using Domain.Responses;
using Infrastructure.DTOs;

namespace Infrastructure.Interfaces;

public interface ICategoryService
{
   Task<Result<List<CategoryResponseDto>>> GetAllAsync();
    Task<Result<CategoryResponseDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateCategoryDto dto);
    Task<Result<bool>> UpdateAsync(UpdateCategoryDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    //------------------
    Task<Result<List<GetCategoriesWithProducts>>> GetCategoriesWithProductsAsync();
}
