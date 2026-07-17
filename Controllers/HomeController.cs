using Microsoft.AspNetCore.Mvc;
using SamTracks.Services;

namespace SamTracks.Controllers
{
    public class HomeController : Controller
    {
        private readonly HeroService _heroService;
        private readonly TrackingPriceService _priceService;
        private readonly IConfiguration _config;

        public HomeController(HeroService heroService, TrackingPriceService priceService, IConfiguration config)
        {
            _heroService = heroService;
            _priceService = priceService;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var hero = await _heroService.GetAsync();
            var price = await _priceService.GetAsync();
            var whatsAppNumber = _config["WhatsApp:Number"];
            var whatsAppMsg = Uri.EscapeDataString(_config["WhatsApp:TrackingMessage"] ?? "Hi SamTracks!");

            ViewBag.Hero = hero;
            ViewBag.TrackingPrice = price;
            ViewBag.WhatsAppUrl = $"https://wa.me/{whatsAppNumber}?text={whatsAppMsg}";

            return View();
        }

        public IActionResult PrivacyPolicy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
