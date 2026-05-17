using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EcomApp.Models;
using Services.Contracts;

namespace EcomApp.Controllers;
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IServiceManager _serviceManager;

    public HomeController(ILogger<HomeController> logger, IServiceManager serviceManager)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceManager = serviceManager ?? throw new ArgumentNullException(nameof(serviceManager));
    }

    public IActionResult Index()
    {
        try
        {
            var categories = _serviceManager.CategoryService.GetAllCategories(false);
            var allProducts = _serviceManager.ProductService.GetAllProducts(false);

            ViewData["Categories"] = categories;
            ViewData["Products"] = allProducts;

            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while loading the Index page.");
            return RedirectToAction("Error");
        }
    }

    public IActionResult Privacy()
    {
        _logger.LogInformation("Privacy policy page accessed.");
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var errorViewModel = new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        };
        _logger.LogError($"Error occurred with RequestId: {errorViewModel.RequestId}");
        return View(errorViewModel);
    }
}
