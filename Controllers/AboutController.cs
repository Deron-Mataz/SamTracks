using Microsoft.AspNetCore.Mvc;
using SamTracks.Services;

namespace SamTracks.Controllers
{
    public class AboutController : Controller
    {
        private readonly TeamService _teamService;

        public AboutController(TeamService teamService)
        {
            _teamService = teamService;
        }

        public async Task<IActionResult> Index()
        {
            var team = await _teamService.GetAllAsync();
            return View(team);
        }
    }

}
