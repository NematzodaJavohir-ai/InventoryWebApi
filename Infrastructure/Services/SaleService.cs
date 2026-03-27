
using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.DTOs;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class SaleService(DataContext context) :ISaleService
{
    public async Task<Result<List<SaleResponseDto>>> GetAllAsync()
    {
        var sales = await context.Sales
            .Include(s => s.Product)
            .Select(s => new SaleResponseDto
            {
                Id = s.Id,
                ProductName = s.Product.Name,
                QuantitySold = s.QuantitySold,
                TotalPrice = s.QuantitySold * s.Product.Price, 
                SaleDate = s.SaleDate
            })
            .ToListAsync();

        return Result<List<SaleResponseDto>>.Success(sales);
    }

    public async Task<Result<int>> CreateAsync(CreateSaleDto dto)
    {
        
        var product = await context.Products.FindAsync(dto.ProductId);
        if (product == null)
            return Result<int>.Failure("Product not found", 404);

        
        if (product.QuantityInStock < dto.QuantitySold)
        {
            return Result<int>.Failure(
                $"Not enough stock. Available: {product.QuantityInStock}, Requested: {dto.QuantitySold}", 
                400);
        }

        
        using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            
            var sale = new Sale
            {
                ProductId = dto.ProductId,
                QuantitySold = dto.QuantitySold,
                SaleDate = dto.SaleDate == default ? DateTime.UtcNow : dto.SaleDate
            };

           
            product.QuantityInStock -= dto.QuantitySold;

            context.Sales.Add(sale);
            await context.SaveChangesAsync();

          
            await transaction.CommitAsync();

            return Result<int>.Success(sale.Id, 201);
        }
        catch (Exception)
        {
            
            await transaction.RollbackAsync();
            throw;
        }
    }
//-----
    public async Task<Result<List<SaleByDateResponseDto>>> GetSalesByDateAsync(DateTime fromDate, DateTime toDate)
{
    
    var start = fromDate.ToUniversalTime();
    var end = toDate.ToUniversalTime();

    var sales = await context.Sales
        .Where(s => s.SaleDate >= start && s.SaleDate <= end)
        .Select(s => new SaleByDateResponseDto
        {
            SaleId = s.Id,
            ProductName = s.Product.Name, 
            QuantitySold = s.QuantitySold,
            SaleDate = s.SaleDate
        })
        .ToListAsync();

    return Result<List<SaleByDateResponseDto>>.Success(sales);
}
public async Task<Result<List<TopProductResponseDto>>> GetTopProductsAsync()
{
    var topProducts = await context.Sales
        .GroupBy(s => s.Product.Name) 
        .Select(group => new TopProductResponseDto
        {
            ProductName = group.Key,
            TotalSold = group.Sum(s => s.QuantitySold)
        })
        .OrderByDescending(res => res.TotalSold) 
        .Take(5) 
        .ToListAsync();

    return Result<List<TopProductResponseDto>>.Success(topProducts);
}
}