using Microsoft.AspNetCore.Mvc;
using SamTracks.Models;
using SamTracks.Services;

namespace SamTracks.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ReviewService _reviewService;

        public ReviewsController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _reviewService.GetOnlyApprovedAsync();
            var vm = new ReviewsViewModel
            {
                Reviews = reviews,
                TotalCount = reviews.Count,
                AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0,
                NewReview = new ReviewFormModel()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(ReviewFormModel form)
        {
            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = "Please fill in all fields correctly.";
                return RedirectToAction(nameof(Index));
            }

            if (form.Rating < 1 || form.Rating > 5)
            {
                TempData["ReviewError"] = "Please select a rating between 1 and 5.";
                return RedirectToAction(nameof(Index));
            }

            await _reviewService.SubmitAsync(form);
            TempData["ReviewSuccess"] = "Thank you! Your review has been submitted and is pending approval.";
            return RedirectToAction(nameof(Index));
        }
    }
}
