using BusinessLogic.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdminMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IFitnessClassService _fitnessClassService;

        public HomeController(IFitnessClassService fitnessClassService)
        {
            _fitnessClassService = fitnessClassService;
        }

        public async Task<IActionResult> Index()
        {
            var upcomingClasses = await _fitnessClassService.GetUpcomingAsync();
            return View(upcomingClasses);
        }
    }
}