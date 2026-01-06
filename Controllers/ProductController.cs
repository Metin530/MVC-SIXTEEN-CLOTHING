using Microsoft.AspNetCore.Mvc;

namespace MVC_SIXTEEN_CLOTHING.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
