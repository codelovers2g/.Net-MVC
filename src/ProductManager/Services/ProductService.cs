using ProductManager.Models;

namespace ProductManager.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products =
    [
        new Product { Id = 1, Name = "Laptop", Price = 999.99m, Description = "High performance laptop" },
        new Product { Id = 2, Name = "Smartphone", Price = 599.99m, Description = "Latest model smartphone" }
    ];

    public IEnumerable<Product> GetAllProducts()
    {
        return _products;
    }

    public void AddProduct(Product product)
    {
        product.Id = _products.Count != 0 ? _products.Max(p => p.Id) + 1 : 1;
        _products.Add(product);
    }
}
