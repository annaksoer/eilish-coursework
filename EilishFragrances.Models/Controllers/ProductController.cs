using Microsoft.AspNetCore.Mvc;

namespace EilishFragrances.Controllers
{
    public class ProductController : Controller
    {
        // Відкриває сторінку деталей. id передається в URL
        public IActionResult Details(int id)
        {
            // Передаємо ID товару на сторінку, щоб React знав, що завантажувати
            ViewBag.ProductId = id; 
            return View();
        }
    }
}