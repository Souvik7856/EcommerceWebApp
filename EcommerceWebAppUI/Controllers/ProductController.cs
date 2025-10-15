using Microsoft.AspNetCore.Mvc;

namespace EcommerceWebAppUI.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
