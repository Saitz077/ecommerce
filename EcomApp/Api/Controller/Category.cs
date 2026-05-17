using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace EcomApp.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/Category
        [HttpGet]
        public IActionResult GetAllCategories()
        {
            var categories = _categoryService.GetAllCategories(trackChanges: false);
            return Ok(categories);
        }

        // GET: api/Category/{id}
        [HttpGet("{id}")]
        public IActionResult GetCategoryDetails(int id)
        {
            var category = _categoryService.GetCategoryById(id, trackChanges: false);
            if (category == null)
                return NotFound(new { Message = "Category not found" });

            return Ok(category);
        }

        // POST: api/Category
        [HttpPost]
        public IActionResult CreateCategory([FromBody] Category category)
        {
            if (category == null)
                return BadRequest("Category data is required.");

            _categoryService.CreateCategory(category);
            return Ok(new { Message = "Category created successfully." });
        }
    }
}