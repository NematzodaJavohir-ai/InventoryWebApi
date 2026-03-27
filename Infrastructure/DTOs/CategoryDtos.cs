using System.ComponentModel.DataAnnotations;

namespace Infrastructure.DTOs; 
public class CreateCategoryDto
{
    [Required(ErrorMessage = "Name is required !!!")]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}

public class UpdateCategoryDto
{
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required !!!")]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}
public class CategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
public class GetCategoriesWithProducts
{
    public int CategoryId{get;set;}
    public string CategoryName { get; set; } = string.Empty;
    
    public List<ProductShortResponseDto> Products {get;set;}=[];

    
    

}