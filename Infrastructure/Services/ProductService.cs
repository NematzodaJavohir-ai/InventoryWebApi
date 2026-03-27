using System;
using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.DTOs;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class ProductService(DataContext context) : IProductService
{
    public async Task<Result<int>> CreateAsync(CreateProductDto dto)
    {
        var hasname = await context.Products.AnyAsync(p => p.Name.ToLower() == dto.Name.ToLower());
        if (hasname)
            return Result<int>.Failure($"Product with name {dto.Name} alredy exists !", 400);

        if (!await context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return Result<int>.Failure("The selected category does not exist", 400);


        if (!await context.Suppliers.AnyAsync(s => s.Id == dto.SupplierId))
            return Result<int>.Failure("The selected supplier does not exist", 400);

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            QuantityInStock = dto.QuantityInStock,
            CategoryId = dto.CategoryId,
            SupplierId = dto.SupplierId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        return Result<int>.Success(product.Id, 201);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product == null) return Result<bool>.Failure("Product not found", 404);


        var hasSales = await context.Sales.AnyAsync(s => s.ProductId == id);
        if (hasSales)
            return Result<bool>.Failure("Cannot delete product because it has sales records", 400);

        context.Products.Remove(product);
        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

   public async Task<Result<List<ProductResponseDto>>> GetAllAsync(int pageNumber, int pageSize)
{
    
    var skip = (pageNumber - 1) * pageSize;

    var data = await context.Products
        .OrderBy(p => p.Id) 
        .Skip(skip)
        .Take(pageSize)
        .Select(p => new ProductResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            QuantityInStock = p.QuantityInStock,
            CategoryName = p.Category.Name,
            SupplierName = p.Supplier.Name
        })
        .ToListAsync();

    return Result<List<ProductResponseDto>>.Success(data);
}
    public async Task<Result<ProductResponseDto>> GetByIdAsync(int id)
    {
        var p = await context.Products
            .Include(x => x.Category)
            .Include(x => x.Supplier)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null) return Result<ProductResponseDto>.Failure("Product not found", 404);

        return Result<ProductResponseDto>.Success(new ProductResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            QuantityInStock = p.QuantityInStock,
            CategoryName = p.Category.Name,
            SupplierName = p.Supplier.Name
        });
    }



    public async Task<Result<bool>> UpdateAsync(UpdateProductDto dto)
    {
        var product = await context.Products.FindAsync(dto.Id);
        if (product == null) return Result<bool>.Failure("Product not found", 404);

        var isNameTaken = await context.Products
            .AnyAsync(p => p.Name.ToLower() == dto.Name.ToLower() && p.Id != dto.Id);
        if (isNameTaken)
            return Result<bool>.Failure("Another product already has this name", 400);

        if (!await context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return Result<bool>.Failure("Category not found", 400);

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.QuantityInStock = dto.QuantityInStock;
        product.CategoryId = dto.CategoryId;
        product.SupplierId = dto.SupplierId;

        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }



    //--
    public async Task<Result<List<LowStockProductResponseDto>>> GetLowStockProductsAsync()
    {
        var products = await context.Products
            .Where(p => p.QuantityInStock < 5)
            .Select(p => new LowStockProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                QuantityInStock = p.QuantityInStock
            })
            .ToListAsync();

        return Result<List<LowStockProductResponseDto>>.Success(products);
    }

    public async Task<Result<ProductFullDetailsDto>> GetProductDetailsAsync(int id)
{
    var product = await context.Products
        .Include(p => p.Category)
        .Include(p => p.Supplier)
        .Include(p => p.Sales)
        .Include(p => p.StockAdjustments)
        .Where(p => p.Id == id)
        .Select(p => new ProductFullDetailsDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            QuantityInStock = p.QuantityInStock,
            Category = p.Category.Name,
            Supplier = p.Supplier.Name,
            Sales = p.Sales.Select(s => new SaleShortDto
            {
                Quantity = s.QuantitySold,
                Date = s.SaleDate
            }).ToList(),
            Adjustments = p.StockAdjustments.Select(sa => new AdjustmentShortDto
            {
                Amount = sa.AdjustmentAmount,
                Date = sa.AdjustmentDate,
                Reason = sa.Reason ?? "Not specified"
            }).ToList()
        })
        .FirstOrDefaultAsync();

    if (product == null)
    {
        return Result<ProductFullDetailsDto>.Failure("Product not found", 404);
    }

    return Result<ProductFullDetailsDto>.Success(product);
}



    
}

