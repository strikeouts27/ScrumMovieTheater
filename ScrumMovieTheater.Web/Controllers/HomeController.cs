using Microsoft.AspNetCore.Mvc;
using ScrumMovieTheater.Web.Models;
using System.Diagnostics;

namespace ScrumMovieTheater.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public class MoviesController : Controller
        {
            public IActionResult Index()
            {
                return View();
            }
        }
    }
}
