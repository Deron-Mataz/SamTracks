using Microsoft.AspNetCore.Mvc;
using SamTracks.Services;

namespace SamTracks.Controllers
{
    public class ContactController : Controller
    {
        private readonly ContactService _contactService;
        private readonly IConfiguration _config;

        public ContactController(ContactService contactService, IConfiguration config)
        {
            _contactService = contactService;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var contact = await _contactService.GetAsync();
            var whatsAppNumber = _config["WhatsApp:Number"];
            ViewBag.WhatsAppUrl = $"https://wa.me/{whatsAppNumber}";
            return View(contact);
        }
    }
}
