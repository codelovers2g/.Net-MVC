using Microsoft.AspNetCore.Mvc;
using ProductManager.Mappings;
using ProductManager.Models;
using ProductManager.Services;
using ProductManager.ViewModels;

namespace ProductManager.Controllers;

public class ProductController(IProductService productService) : Controller
{
    private readonly IProductService _productService = productService;

    // GET: /Product/Index
    public IActionResult Index()
    {
        IEnumerable<ProductViewModel> products = _productService.GetAllProducts().Select(p => p.ToViewModel());
        return View(products);
    }

    // GET: /Product/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Product/Create
    [HttpPost]
    public IActionResult Create(ProductViewModel model)
    {
        if (ModelState.IsValid)
        {
            Product product = model.ToModel();
            _productService.AddProduct(product);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }
}
