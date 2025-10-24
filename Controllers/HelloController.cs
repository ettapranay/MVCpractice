using Microsoft.AspNetCore.Mvc;

namespace MVCpractice.Controllers
{
    public class HelloController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Message"] = "Hello, ASP.NET MVC!";
            ViewData["Time"] = DateTime.Now.ToString("F");

            return View();
        }
    }
}
