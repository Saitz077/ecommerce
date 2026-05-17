using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace ECommerce.Controllers
{
    [Route("[controller]/[action]")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // Tüm kategorileri listeleyen sayfa
        public IActionResult Index()
        {
            var categories = _categoryService.GetAllCategories(trackChanges: false);
            return View(categories);
        }

        // Belirli bir kategorinin ürünlerini listeleyen sayfa
        public IActionResult Products(int id)
        {
            var category = _categoryService.GetCategoryById(id, trackChanges: false);
            if (category == null)
                return NotFound("Category not found");

            return View(category.Products);
        }
    }
}
