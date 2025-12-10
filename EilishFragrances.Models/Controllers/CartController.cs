using Microsoft.AspNetCore.Mvc;
using EilishFragrances.Data;
using EilishFragrances.Models;
using EilishFragrances.Extensions; // Тут живуть наші методи для сесії
using System.Collections.Generic;
using System.Linq;

namespace EilishFragrances.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            return View(cart);
        }

        [HttpGet]
        public IActionResult GetCartCount()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            int totalCount = cart.Sum(x => x.Quantity);
            return Json(totalCount);
        }
        
        [HttpPost]
        public IActionResult Remove(int productId, int variantId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");

            if (cart != null)
            {
                var itemToRemove = cart.FirstOrDefault(i => i.ProductId == productId && i.VariantId == variantId);
                if (itemToRemove != null)
                {
                    cart.Remove(itemToRemove);
                    HttpContext.Session.SetObjectAsJson("Cart", cart);
                }
            }

            return RedirectToAction("Index");
        }
        
        [HttpPost]
        public IActionResult Add(int productId, int variantId, int quantity)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            var variant = _context.ProductVariants.FirstOrDefault(v => v.Id == variantId);

            if (product == null || variant == null)
            {
                return Json(new { success = false, message = "Product error" });
            }
            
            List<CartItem> cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            
            var existingItem = cart.FirstOrDefault(i => i.ProductId == productId && i.VariantId == variantId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    VariantId = variant.Id,
                    ProductName = product.Name,
                    Size = variant.Size,
                    Price = variant.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }
            
            HttpContext.Session.SetObjectAsJson("Cart", cart);
            
            int totalCount = cart.Sum(x => x.Quantity);
            return Json(new { success = true, cartCount = totalCount, message = "Added to cart!" });
        }
    }
}