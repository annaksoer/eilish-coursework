using Microsoft.AspNetCore.Mvc;

namespace EilishFragrances.Controllers
{
    public class ShopController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}