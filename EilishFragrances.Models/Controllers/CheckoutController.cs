using Microsoft.AspNetCore.Mvc;
using EilishFragrances.Data;
using EilishFragrances.Models;
using EilishFragrances.Extensions; // Для роботи з сесією
using System.Collections.Generic;
using System.Linq;

namespace EilishFragrances.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Показати сторінку оформлення (GET)
        [HttpGet]
        public IActionResult Index()
        {
            // Перевіряємо, чи є товари в кошику
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            if (cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart"); // Якщо пусто, кидаємо назад у кошик
            }

            // Передаємо суму замовлення у View, щоб показати клієнту
            ViewBag.CartTotal = cart.Sum(x => x.Total);
            ViewBag.CartItems = cart;

            return View(new Order()); // Повертаємо пусту модель Order для заповнення форми
        }

        // 2. Обробити кнопку "Place Order" (POST)
        [HttpPost]
        public IActionResult Index(Order order)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");

            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            // Якщо форма заповнена правильно (всі Required поля є)
            if (ModelState.IsValid)
            {
                // 1. Дозаповнюємо дані замовлення
                order.OrderDate = DateTime.Now;
                order.TotalAmount = cart.Sum(x => x.Total);
                order.OrderItems = new List<OrderItem>();

                // 2. Переносимо товари з кошика в базу даних (OrderItem)
                foreach (var item in cart)
                {
                    var orderItem = new OrderItem
                    {
                        ProductVariantId = item.VariantId,
                        Quantity = item.Quantity,
                        PriceAtPurchase = item.Price
                    };
                    order.OrderItems.Add(orderItem);
                }

                // 3. Зберігаємо в базу
                _context.Orders.Add(order);
                _context.SaveChanges();

                // 4. Очищаємо кошик
                HttpContext.Session.Remove("Cart");

                // 5. Переходимо на сторінку подяки
                return RedirectToAction("ThankYou");
            }

            // Якщо є помилки у формі, показуємо її знову
            ViewBag.CartTotal = cart.Sum(x => x.Total);
            ViewBag.CartItems = cart;
            return View(order);
        }

        public IActionResult ThankYou()
        {
            return View();
        }
    }
}