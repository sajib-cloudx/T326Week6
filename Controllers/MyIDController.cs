using Microsoft.AspNetCore.Mvc;

namespace T326Week6.Controllers
{
    public class MyIDController : Controller
    {
        public IActionResult DescribeMySelf()
        {
            return View();
        }
    }
}