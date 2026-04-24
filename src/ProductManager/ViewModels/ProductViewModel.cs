using System.ComponentModel.DataAnnotations;

namespace ProductManager.ViewModels;

public class ProductViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name is required")]
    [Display(Name = "Product Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 10000.00, ErrorMessage = "Price must be between 0.01 and 10000.00")]
    public decimal Price { get; set; }

    public string? Description { get; set; }
}
