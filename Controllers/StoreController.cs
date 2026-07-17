using Microsoft.AspNetCore.Mvc;
using SamTracks.Models;
using SamTracks.Services;

namespace SamTracks.Controllers
{
    public class StoreController : Controller
    {
        private readonly ProductService _productService;
        private readonly IConfiguration _config;

        public StoreController(ProductService productService, IConfiguration config)
        {
            _productService = productService;
            _config = config;
        }

        public async Task<IActionResult> Index(string? search, double? minPrice, double? maxPrice)
        {
            var products = await _productService.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(search))
                products = products.Where(p =>
                    p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Condition.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Color.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Storage.Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();

            if (minPrice.HasValue)
                products = products.Where(p => p.Price >= minPrice.Value).ToList();

            if (maxPrice.HasValue && maxPrice.Value > 0)
                products = products.Where(p => p.Price <= maxPrice.Value).ToList();

            var whatsAppNumber = _config["WhatsApp:Number"];
            var whatsAppMsg = Uri.EscapeDataString(_config["WhatsApp:StoreMessage"] ?? "Hi SamTracks!");

            var vm = new ProductViewModel
            {
                Products = products.Where(p => p.IsAvailable).ToList(),
                SearchQuery = search ?? string.Empty,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                WhatsAppNumber = whatsAppNumber ?? string.Empty,
                WhatsAppMessage = whatsAppMsg
            };

            return View(vm);
        }
    }
}
