using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Entities.Models;
using Services.Contracts;
using System.IO;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace EcomApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminProductImageController : Controller
    {
        private readonly IProductImageService _productImageService;
        private readonly IProductService _productService;

        public AdminProductImageController(IProductImageService productImageService, IProductService productService)
        {
            _productImageService = productImageService;
            _productService = productService;
        }

        // Belirli bir ürünün resimlerini listele
        public IActionResult Index(int productId)
        {
            var product = _productService.GetOneProduct(productId, false);
            if (product == null)
            {
                return NotFound();
            }

            ViewData["Product"] = product;
            var images = _productImageService.GetImagesByProductId(productId, false);
            return View(images);
        }

        // Fotoğraf ekleme sayfasını aç
        public IActionResult UploadImage(int productId)
        {
            Console.WriteLine($"View'e gönderilen ProductId: {productId}"); // Test için log ekleyin

            var product = _productService.GetOneProduct(productId, false);
            if (product == null)
            {
                return NotFound();
            }

            ViewData["ProductId"] = productId; // View'e doğru ID'yi gönderiyoruz.
            return View();
        }


        // Fotoğraf yükleme işlemi
        [HttpPost]
        public async Task<IActionResult> UploadImage([FromForm] int productId, IFormFile imageFile, bool isPrimary)
        {
            Console.WriteLine($"Gelen ProductId: {productId}"); // LOG EKLE

            if (productId == 0)
            {
                ModelState.AddModelError("", "Ürün ID alınamadı.");
                return View();
            }

            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("", "Lütfen bir resim seçin.");
                return View();
            }

            var product = _productService.GetOneProduct(productId, false);
            if (product == null)
            {
                return NotFound();
            }

            string fileName = $"{productId}_{Path.GetFileName(imageFile.FileName)}";
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            var productImage = new ProductImage
            {
                ProductId = productId,
                ImageUrl = $"/images/{fileName}",
                IsPrimary = isPrimary,
                UploadedAt = DateTime.UtcNow
            };

            _productImageService.CreateImage(productImage);

            return RedirectToAction("Index", "AdminProduct", new { area = "Admin" });
        }

        // Resmi silme işlemi
        [HttpPost]
        public IActionResult Delete(int imageId, int productId)
        {
            var image = _productImageService.GetImageById(imageId, false);
            if (image == null)
            {
                return NotFound();
            }

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImageUrl.TrimStart('/'));

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _productImageService.DeleteImage(image);

            return RedirectToAction("Index", new { productId });
        }
    }
}
