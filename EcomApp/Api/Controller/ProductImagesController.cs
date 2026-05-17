using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

[ApiController]
[Route("api/[controller]")]
public class ProductImagesController : ControllerBase
{
    private readonly IProductImageService _productImageService;

    public ProductImagesController(IProductImageService productImageService)
    {
        _productImageService = productImageService ?? throw new ArgumentNullException(nameof(productImageService));
    }

    [HttpPost("{productId}")]
    public async Task<IActionResult> UploadImage(int productId, IFormFile imageFile)
    {
        if (imageFile == null || imageFile.Length == 0)
            return BadRequest("Image file is required.");

        try
        {
            // Dosya ad� ve yolu
            var fileName = $"{productId}.jpg";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            // Yeni resim objesini olu�tur
            var productImage = new ProductImage
            {
                ProductId = productId,
                ImageUrl = $"/images/{fileName}",
                IsPrimary = true,
                UploadedAt = DateTime.UtcNow
            };

            // Servis �zerinden resmi olu�tur
            _productImageService.CreateImage(productImage);

            return Ok(productImage);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
