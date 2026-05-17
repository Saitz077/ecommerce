using Microsoft.AspNetCore.Mvc;
using Services;
using System.Linq;
using Entities.Models;
using Services.Contracts;

namespace EcomApp.Controllers
{
    [Route("[controller]/[action]")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // T�m �r�nlerin listelendi�i sayfa
        public IActionResult Index()
        {
            var products = _productService.GetAllProducts(false);
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = _productService.GetOneProduct(id, false);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }


        // �r�n arama i�lemleri
        [HttpPost]
        public IActionResult Search(string searchTerm, int? categoryId)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return RedirectToAction("Index");
            }

            var products = _productService.SearchProducts(searchTerm, false);

            // Eğer kategori seçilmişse, o kategoriye ait ürünleri filtrele
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value);
            }

            return View("Index", products);
        }



    }
}
