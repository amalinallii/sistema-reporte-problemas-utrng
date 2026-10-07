using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
