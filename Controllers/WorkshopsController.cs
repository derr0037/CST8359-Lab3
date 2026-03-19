using Microsoft.AspNetCore.Mvc;

namespace Lab3.Controllers
{
    public class WorkshopsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
