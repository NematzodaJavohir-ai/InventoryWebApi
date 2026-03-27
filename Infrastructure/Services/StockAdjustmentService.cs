using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.DTOs;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class StockAdjustmentService(DataContext context) :IStockAdjustmentService
{
    public async Task<Result<List<StockAdjustmentResponseDto>>> GetAllAsync()
    {
        var adjustments = await context.StockAdjustments
            .Include(a => a.Product)
            .Select(a => new StockAdjustmentResponseDto
            {
                Id = a.Id,
                ProductName = a.Product.Name,
                AdjustmentAmount = a.AdjustmentAmount,
                Reason = a.Reason,
                AdjustmentDate = a.AdjustmentDate
            })
            .ToListAsync();

        return Result<List<StockAdjustmentResponseDto>>.Success(adjustments);
    }

    public async Task<Result<int>> CreateAsync(CreateStockAdjustmentDto dto)
    {
        
        var product = await context.Products.FindAsync(dto.ProductId);
        if (product == null)
            return Result<int>.Failure("Product not found", 404);

      
        if (dto.AdjustmentAmount < 0 && product.QuantityInStock + dto.AdjustmentAmount < 0)
        {
            return Result<int>.Failure(
                $"Cannot adjust stock below zero. Current stock: {product.QuantityInStock}", 
                400);
        }

        
        using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            var adjustment = new StockAdjustment
            {
                ProductId = dto.ProductId,
                AdjustmentAmount = dto.AdjustmentAmount,
                Reason = dto.Reason,
                AdjustmentDate = DateTime.UtcNow
            };

           
            product.QuantityInStock += dto.AdjustmentAmount;

            context.StockAdjustments.Add(adjustment);
            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return Result<int>.Success(adjustment.Id, 201);
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw; 
        }
    }

    public async Task<Result<List<StockAdjustmentHistoryDto>>> GetHistoryByProductIdAsync(int productId)
{
    var history = await context.StockAdjustments
        .Where(sa => sa.ProductId == productId)
        .OrderByDescending(sa => sa.AdjustmentDate) 
        .Select(sa => new StockAdjustmentHistoryDto
        {
            AdjustmentDate = sa.AdjustmentDate,
            Amount = sa.AdjustmentAmount,
            Reason = sa.Reason ?? "Not specified"
        })
        .ToListAsync();

    if (history.Count == 0)
    {
        return Result<List<StockAdjustmentHistoryDto>>.Failure("History for this product was not found", 404);
    }

    return Result<List<StockAdjustmentHistoryDto>>.Success(history);
}
}