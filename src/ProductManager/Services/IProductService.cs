using ProductManager.Models;

namespace ProductManager.Services;

public interface IProductService
{
    IEnumerable<Product> GetAllProducts();
    void AddProduct(Product product);
}
