using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ivan_quiz4_dotnet.Models;

namespace ivan_quiz4_dotnet.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.DbMessage = "Database access has already been done on April 6, 2026 by Ivan Ideal.";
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