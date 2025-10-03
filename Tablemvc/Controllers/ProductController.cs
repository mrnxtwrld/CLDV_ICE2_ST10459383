using Microsoft.AspNetCore.Mvc;
using Tablemvc.Models;
using Tablemvc.Service;

namespace Tablemvc.Controllers
{

    public class ProductController : Controller
    {
        private readonly TableStorageService _service;

        public ProductController(TableStorageService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _service.GetProductsAsync();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            product.PartitionKey = "gear-surf-surfboards";
            product.RowKey = Guid.NewGuid().ToString();
            await _service.AddProductAsync(product);
            return RedirectToAction("Index");
        }
    }
}
