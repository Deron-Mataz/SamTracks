using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SamTracks.Models;
using SamTracks.Services;
using System.Security.Claims;

namespace SamTracks.Controllers
{
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly FirebaseService _firebase;
        private readonly ProductService _productService;
        private readonly ReviewService _reviewService;
        private readonly TeamService _teamService;
        private readonly ContactService _contactService;
        private readonly HeroService _heroService;
        private readonly TrackingPriceService _priceService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            FirebaseService firebase,
            ProductService productService,
            ReviewService reviewService,
            TeamService teamService,
            ContactService contactService,
            HeroService heroService,
            TrackingPriceService priceService,
            ILogger<AdminController> logger)
        {
            _firebase = firebase;
            _productService = productService;
            _reviewService = reviewService;
            _teamService = teamService;
            _contactService = contactService;
            _heroService = heroService;
            _priceService = priceService;
            _logger = logger;
        }

        // ─── Auth ──────────────────────────────────────────────────────────────

        [HttpGet("Login")]
        public IActionResult Login() => View(new AdminLoginModel());

        [HttpPost("Login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AdminLoginModel model)
        {
            var (idToken, error) = await _firebase.SignInWithEmailPasswordAsync(model.Email, model.Password);
            if (idToken == null)
            {
                model.ErrorMessage = error ?? "Invalid credentials.";
                return View(model);
            }

            var uid = await _firebase.VerifyIdTokenAsync(idToken);
            if (uid == null)
            {
                model.ErrorMessage = "Token verification failed.";
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.Email),
                new Claim(ClaimTypes.NameIdentifier, uid),
                new Claim("IdToken", idToken)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = true });

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet("Logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        // ─── Dashboard ─────────────────────────────────────────────────────────

        [HttpGet("Dashboard")]
        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.ProductCount = (await _productService.GetAllAsync()).Count;
            ViewBag.ReviewCount = (await _reviewService.GetAllAsync()).Count;
            ViewBag.PendingReviews = (await _reviewService.GetAllAsync()).Count(r => !r.IsApproved);
            ViewBag.TeamCount = (await _teamService.GetAllAsync()).Count;
            return View();
        }

        // ─── Products ──────────────────────────────────────────────────────────

        [HttpGet("Products")]
        [Authorize]
        public async Task<IActionResult> Products()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }

        [HttpGet("Products/Create")]
        [Authorize]
        public IActionResult CreateProduct() => View("ProductForm", new ProductFormModel());

        [HttpPost("Products/Create")]
        [Authorize]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(50_000_000)] // 50 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 50_000_000)]
        public async Task<IActionResult> CreateProduct(ProductFormModel form)
        {
            // Explicitly read uploaded files — model binding of List<IFormFile> is unreliable
            form.NewImages = Request.Form.Files
                .Where(f => f.Name == "NewImages" && f.Length > 0)
                .ToList();

            _logger.LogInformation("CreateProduct: {Count} file(s) received.", form.NewImages.Count);

            await _productService.CreateAsync(form);
            TempData["Success"] = "Product created successfully.";
            return RedirectToAction(nameof(Products));
        }

        [HttpGet("Products/Edit/{id}")]
        [Authorize]
        public async Task<IActionResult> EditProduct(string id)
        {
            var p = await _productService.GetByIdAsync(id);
            if (p == null) return NotFound();
            var form = new ProductFormModel
            {
                Id = p.Id, Name = p.Name, Condition = p.Condition,
                BatteryPercent = p.BatteryPercent, Price = p.Price,
                Description = p.Description, Storage = p.Storage,
                Color = p.Color, IsAvailable = p.IsAvailable,
                ExistingImageUrls = p.ImageUrls
            };
            return View("ProductForm", form);
        }

        [HttpPost("Products/Edit/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(50_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 50_000_000)]
        public async Task<IActionResult> EditProduct(ProductFormModel form)
        {
            form.NewImages = Request.Form.Files
                .Where(f => f.Name == "NewImages" && f.Length > 0)
                .ToList();

            _logger.LogInformation("EditProduct {Id}: {Count} new file(s) received.", form.Id, form.NewImages.Count);

            await _productService.UpdateAsync(form);
            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction(nameof(Products));
        }

        [HttpPost("Products/Delete/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            await _productService.DeleteAsync(id);
            TempData["Success"] = "Product deleted.";
            return RedirectToAction(nameof(Products));
        }

        [HttpPost("Products/DeleteImage")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProductImage(string productId, string imageUrl)
        {
            await _productService.DeleteImageAsync(productId, imageUrl);
            TempData["Success"] = "Image removed.";
            return RedirectToAction("EditProduct", new { id = productId });
        }

        // ─── Reviews ───────────────────────────────────────────────────────────

        [HttpGet("Reviews")]
        [Authorize]
        public async Task<IActionResult> Reviews()
        {
            var reviews = await _reviewService.GetAllAsync();
            return View(reviews);
        }

        [HttpPost("Reviews/Approve/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveReview(string id)
        {
            await _reviewService.ApproveAsync(id);
            TempData["Success"] = "Review approved.";
            return RedirectToAction(nameof(Reviews));
        }

        [HttpPost("Reviews/Delete/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(string id)
        {
            await _reviewService.DeleteAsync(id);
            TempData["Success"] = "Review deleted.";
            return RedirectToAction(nameof(Reviews));
        }

        // ─── Team ──────────────────────────────────────────────────────────────

        [HttpGet("Team")]
        [Authorize]
        public async Task<IActionResult> Team()
        {
            var members = await _teamService.GetAllAsync();
            return View(members);
        }

        [HttpGet("Team/Create")]
        [Authorize]
        public IActionResult CreateTeamMember() => View("TeamMemberForm", new TeamMemberFormModel());

        [HttpPost("Team/Create")]
        [Authorize]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(20_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 20_000_000)]
        public async Task<IActionResult> CreateTeamMember(TeamMemberFormModel form)
        {
            var file = Request.Form.Files.FirstOrDefault(f => f.Name == "NewImage" && f.Length > 0);
            if (file != null) form.NewImage = file;

            await _teamService.CreateAsync(form);
            TempData["Success"] = "Team member added.";
            return RedirectToAction(nameof(Team));
        }

        [HttpGet("Team/Edit/{id}")]
        [Authorize]
        public async Task<IActionResult> EditTeamMember(string id)
        {
            var m = await _teamService.GetByIdAsync(id);
            if (m == null) return NotFound();
            var form = new TeamMemberFormModel
            {
                Id = m.Id, Name = m.Name, Role = m.Role,
                Bio = m.Bio, ExistingImageUrl = m.ImageUrl, SortOrder = m.SortOrder
            };
            return View("TeamMemberForm", form);
        }

        [HttpPost("Team/Edit/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(20_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 20_000_000)]
        public async Task<IActionResult> EditTeamMember(TeamMemberFormModel form)
        {
            var file = Request.Form.Files.FirstOrDefault(f => f.Name == "NewImage" && f.Length > 0);
            if (file != null) form.NewImage = file;

            await _teamService.UpdateAsync(form);
            TempData["Success"] = "Team member updated.";
            return RedirectToAction(nameof(Team));
        }

        [HttpPost("Team/Delete/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTeamMember(string id)
        {
            await _teamService.DeleteAsync(id);
            TempData["Success"] = "Team member removed.";
            return RedirectToAction(nameof(Team));
        }

        // ─── Contact ───────────────────────────────────────────────────────────

        [HttpGet("Contact")]
        [Authorize]
        public async Task<IActionResult> Contact()
        {
            var contact = await _contactService.GetAsync() ?? new ContactDetails();
            return View(contact);
        }

        [HttpPost("Contact")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactDetails model)
        {
            await _contactService.SaveAsync(model);
            TempData["Success"] = "Contact details updated.";
            return RedirectToAction(nameof(Contact));
        }

        // ─── Hero ──────────────────────────────────────────────────────────────

        [HttpGet("Hero")]
        [Authorize]
        public async Task<IActionResult> Hero()
        {
            var hero = await _heroService.GetAsync();
            var form = hero == null ? new HeroFormModel() : new HeroFormModel
            {
                Id = hero.Id, Headline = hero.Headline, SubHeadline = hero.SubHeadline,
                CtaText = hero.CtaText, ExistingImageUrl = hero.ImageUrl,
                TrackingTagline = hero.TrackingTagline
            };
            return View(form);
        }

        [HttpPost("Hero")]
        [Authorize]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(50_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 50_000_000)]
        public async Task<IActionResult> Hero(HeroFormModel form)
        {
            var file = Request.Form.Files.FirstOrDefault(f => f.Name == "NewImage" && f.Length > 0);
            if (file != null)
                form.NewImage = file;

            _logger.LogInformation("Hero save: image file present={HasFile}", file != null);

            await _heroService.SaveAsync(form);
            TempData["Success"] = "Hero content updated.";
            return RedirectToAction(nameof(Hero));
        }

        // ─── Tracking Price ────────────────────────────────────────────────────

        [HttpGet("TrackingPrice")]
        [Authorize]
        public async Task<IActionResult> TrackingPrice()
        {
            var price = await _priceService.GetAsync() ?? new TrackingPrice { Currency = "R" };
            return View(price);
        }

        [HttpPost("TrackingPrice")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TrackingPrice(string id, double monthlyPrice, double annualPrice, string currency, string note, string featuresRaw)
        {
            var model = new TrackingPrice
            {
                Id = id,
                MonthlyPrice = monthlyPrice,
                AnnualPrice = annualPrice,
                Currency = currency ?? "R",
                Note = note ?? string.Empty,
                Features = (featuresRaw ?? string.Empty)
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                    .Select(f => f.Trim())
                    .Where(f => !string.IsNullOrEmpty(f))
                    .ToList()
            };
            await _priceService.SaveAsync(model);
            TempData["Success"] = "Tracking price updated.";
            return RedirectToAction(nameof(TrackingPrice));
        }
    }
}
