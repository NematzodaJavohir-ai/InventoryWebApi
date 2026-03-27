using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.DTOs;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class CategoryService(DataContext context) : ICategoryService
{
    public async Task<Result<List<CategoryResponseDto>>> GetAllAsync()
    {
        var categories = await context.Categories
            .Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync();

        return Result<List<CategoryResponseDto>>.Success(categories);
    }

    public async Task<Result<CategoryResponseDto>> GetByIdAsync(int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
            return Result<CategoryResponseDto>.Failure("Category not found", 404);

        return Result<CategoryResponseDto>.Success(new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name
        });
    }

    public async Task<Result<int>> CreateAsync(CreateCategoryDto dto)
    {

        var exists = await context.Categories
            .AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower());

        if (exists)
            return Result<int>.Failure($"Category with name '{dto.Name}' already exists", 400);

        var category = new Category { Name = dto.Name };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        return Result<int>.Success(category.Id, 201);
    }

    public async Task<Result<bool>> UpdateAsync(UpdateCategoryDto dto)
    {
        var category = await context.Categories.FindAsync(dto.Id);
        if (category == null)
            return Result<bool>.Failure("Category not found", 404);


        var nameExists = await context.Categories
            .AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower() && c.Id != dto.Id);

        if (nameExists)
            return Result<bool>.Failure("Another category with this name already exists", 400);

        category.Name = dto.Name;
        await context.SaveChangesAsync();

        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
            return Result<bool>.Failure("Category not found", 404);


        var hasProducts = await context.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
            return Result<bool>.Failure("Cannot delete category because it contains products. Delete products first!", 400);

        context.Categories.Remove(category);
        await context.SaveChangesAsync();

        return Result<bool>.Success(true);
    }

    public async Task<Result<List<GetCategoriesWithProducts>>> GetCategoriesWithProductsAsync()
    {
        var data = await context.Categories
        .Include(c => c.Products)
        .Select(c => new GetCategoriesWithProducts
        {
           CategoryId = c.Id,
            CategoryName = c.Name,
            Products = c.Products.Select(p => new ProductShortResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price


            }).ToList()
            
        })
        .ToListAsync();
        return Result<List<GetCategoriesWithProducts>>.Success(data);

    }
}