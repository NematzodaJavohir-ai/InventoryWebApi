using Domain.Entities;
using Domain.Responses;
using Infrastructure.Data;
using Infrastructure.DTOs;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class SupplierService(DataContext context) :ISupplierService
{
    public async Task<Result<List<SupplierResponseDto>>> GetAllAsync()
    {
        var suppliers = await context.Suppliers
            .Select(s => new SupplierResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone
            })
            .ToListAsync();

        return Result<List<SupplierResponseDto>>.Success(suppliers);
    }

    public async Task<Result<SupplierResponseDto>> GetByIdAsync(int id)
    {
        var s = await context.Suppliers.FindAsync(id);
        if (s == null) return Result<SupplierResponseDto>.Failure("Supplier not found", 404);

        return Result<SupplierResponseDto>.Success(new SupplierResponseDto
        {
            Id = s.Id,
            Name = s.Name,
            Phone = s.Phone
        });
    }

    public async Task<Result<int>> CreateAsync(CreateSupplierDto dto)
    {
       
        var phoneExists = await context.Suppliers.AnyAsync(s => s.Phone == dto.Phone);
        if (phoneExists)
            return Result<int>.Failure($"Supplier with phone {dto.Phone} already exists", 400);

        var supplier = new Supplier
        {
            Name = dto.Name,
            Phone = dto.Phone
        };

        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();

        return Result<int>.Success(supplier.Id, 201);
    }

    public async Task<Result<bool>> UpdateAsync(UpdateSupplierDto dto)
    {
        var supplier = await context.Suppliers.FindAsync(dto.Id);
        if (supplier == null) return Result<bool>.Failure("Supplier not found", 404);

        
        var phoneTaken = await context.Suppliers
            .AnyAsync(s => s.Phone == dto.Phone && s.Id != dto.Id);
        if (phoneTaken)
            return Result<bool>.Failure("This phone number is already assigned to another supplier", 400);

        supplier.Name = dto.Name;
        supplier.Phone = dto.Phone;

        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var supplier = await context.Suppliers.FindAsync(id);
        if (supplier == null) return Result<bool>.Failure("Supplier not found", 404);

       
        var hasProducts = await context.Products.AnyAsync(p => p.SupplierId == id);
        if (hasProducts)
            return Result<bool>.Failure("Cannot delete supplier because they provide products currently in stock", 400);

        context.Suppliers.Remove(supplier);
        await context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<SupplierWithProductsDto>>> GetSuppliersWithProductsAsync()
{
    var data = await context.Suppliers
        .Include(s => s.Products)
        .Select(s => new SupplierWithProductsDto
        {
            SupplierId = s.Id,
            SupplierName = s.Name,
            Products = s.Products.Select(p => p.Name).ToList()
        })
        .ToListAsync();

    return Result<List<SupplierWithProductsDto>>.Success(data);
}
}