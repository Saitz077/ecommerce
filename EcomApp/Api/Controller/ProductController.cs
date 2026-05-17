using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
namespace EcomApp.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IProductVariationService _productVariationService;

        public ProductController(IProductService productService, IProductVariationService productVariationService)
        {
            _productService = productService;
            _productVariationService = productVariationService;
        }

        // GET: api/Product
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _productService.GetAllProducts(trackChanges: false);
            return Ok(products);
        }

        // GET: api/Product/{id}
        [HttpGet("{id}")]
        public IActionResult GetProductDetails(int id)
        {
            var product = _productService.GetOneProduct(id, trackChanges: false);
            if (product == null)
                return NotFound(new { Message = "Product not found" });

            return Ok(product);
        }

        // GET: api/Product/{id}/variations
        [HttpGet("{id}/variations")]
        public IActionResult GetProductVariations(int id)
        {
            var variations = _productVariationService.GetVariationsByProductId(id, trackChanges: false);
            return Ok(variations);
        }

        // POST: api/Product
        [HttpPost]
        public IActionResult CreateProduct([FromBody] Product product)
        {
            if (product == null)
                return BadRequest("Product data is required.");

            _productService.CreateProduct(product);
            return Ok(new { Message = "Product created successfully." });
        }
    }
}