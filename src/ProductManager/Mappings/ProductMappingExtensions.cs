using ProductManager.Models;
using ProductManager.ViewModels;

namespace ProductManager.Mappings;

public static class ProductMappingExtensions
{
    public static ProductViewModel ToViewModel(this Product product)
    {
        return new ProductViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Description = product.Description
        };
    }

    public static Product ToModel(this ProductViewModel viewModel)
    {
        return new Product
        {
            Id = viewModel.Id,
            Name = viewModel.Name,
            Price = viewModel.Price,
            Description = viewModel.Description
        };
    }
}
