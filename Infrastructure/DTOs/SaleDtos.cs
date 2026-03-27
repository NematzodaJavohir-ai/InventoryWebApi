using System.ComponentModel.DataAnnotations;

namespace Infrastructure.DTOs;

public class CreateSaleDto
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int QuantitySold { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
}

public class SaleResponseDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal TotalPrice { get; set; } // Можно считать как Price * Quantity
    public DateTime SaleDate { get; set; }
}

public class SaleByDateResponseDto
{
    public int SaleId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public DateTime SaleDate { get; set; }
}
public class TopProductResponseDto
{
    public string ProductName { get; set; } = string.Empty;
    public int TotalSold { get; set; }
}