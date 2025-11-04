using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ConsumeApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
