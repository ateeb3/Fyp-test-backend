using Microsoft.AspNetCore.Mvc;

namespace FYP.MVC.Controllers
{
    public class CoordinatorController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
