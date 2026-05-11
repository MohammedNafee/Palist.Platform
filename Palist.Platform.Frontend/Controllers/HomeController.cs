using Microsoft.AspNetCore.Mvc;

namespace Palist.Platform.Frontend.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult About() => View();
        public IActionResult Contact() => View();
        public IActionResult Opportunities() => View();
        public IActionResult Events() => View();
        public IActionResult Dashboard() => View();
        public IActionResult Privacy() => View();
        public IActionResult Error() => View();
    }
}
