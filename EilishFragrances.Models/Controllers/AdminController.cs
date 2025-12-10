using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Для роботи з базою
using EilishFragrances.Data;
using EilishFragrances.Models;

namespace EilishFragrances.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Сторінка входу (Login)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Перевірка пароля
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "admin")
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Wrong username or password";
            return View();
        }

        // 2. Головна панель (Список замовлень)
        public async Task<IActionResult> Dashboard()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login");
            }
            
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // 3. Деталі конкретного замовлення
        public async Task<IActionResult> OrderDetails(int id)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var order = await _context.Orders
                .Include(o => o.OrderItems)             // Завантажити список покупок
                .ThenInclude(oi => oi.ProductVariant)   // Завантажити дані про варіант
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }
        
        // Вихід
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdmin");
            return RedirectToAction("Login");
        }
        
        // Метод для зміни статусу замовлення
        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int orderId, string status)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("OrderDetails", new { id = orderId });
        }
        
        // Метод для видалення замовлення
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            // Перевірка прав адміна
            if (HttpContext.Session.GetString("IsAdmin") != "true") return RedirectToAction("Login");

            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Dashboard");
        }
    }
}