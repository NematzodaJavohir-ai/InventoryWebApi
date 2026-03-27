using System.ComponentModel.DataAnnotations;

namespace Infrastructure.DTOs;

public class CreateSupplierDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Phone(ErrorMessage = "Invalid phone format")]
    public string Phone { get; set; } = string.Empty;
}

public class UpdateSupplierDto : CreateSupplierDto
{
    [Required]
    public int Id { get; set; }
}

public class SupplierResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class SupplierWithProductsDto
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public List<string> Products { get; set; } = []; 
}