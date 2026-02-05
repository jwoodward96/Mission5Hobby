using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission5Hobby.Models;

namespace Mission5Hobby.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Calculator()
        {
            return View();
        }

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
    }
}
