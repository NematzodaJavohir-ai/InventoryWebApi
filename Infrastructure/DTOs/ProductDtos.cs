using System.ComponentModel.DataAnnotations;

namespace Infrastructure.DTOs;

public class CreateProductDto
{
    [Required(ErrorMessage = "Name is required")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int QuantityInStock { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int SupplierId { get; set; }
}

public class UpdateProductDto : CreateProductDto
{
    [Required]
    public int Id { get; set; }
}

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
}
//-------------------------------
public class ProductShortResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

//2
public class LowStockProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int QuantityInStock { get; set; }
}
//3
public class ProductFullDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Supplier { get; set; } = string.Empty;
    
    
    public List<SaleShortDto> Sales { get; set; } = [];
    public List<AdjustmentShortDto> Adjustments { get; set; } = [];
}

public class SaleShortDto
{
    public int Quantity { get; set; }
    public DateTime Date { get; set; }
}

public class AdjustmentShortDto
{
    public int Amount { get; set; }
    public DateTime Date { get; set; }
    public string Reason { get; set; } = string.Empty;
}