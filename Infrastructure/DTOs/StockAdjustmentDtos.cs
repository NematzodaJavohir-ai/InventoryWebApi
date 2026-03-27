using System.ComponentModel.DataAnnotations;

namespace Infrastructure.DTOs;

public class CreateStockAdjustmentDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    public int AdjustmentAmount { get; set; } 

    [Required]
    [MaxLength(200)]
    public string Reason { get; set; } = string.Empty;
}

public class StockAdjustmentResponseDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int AdjustmentAmount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime AdjustmentDate { get; set; }
}

public class StockAdjustmentHistoryDto
{
    public DateTime AdjustmentDate { get; set; }
    public int Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
}