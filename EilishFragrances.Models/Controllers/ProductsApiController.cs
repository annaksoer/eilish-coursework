using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EilishFragrances.Data;
using EilishFragrances.Models;

namespace EilishFragrances.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ProductsApi?search=...
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetProducts(string? search)
        {
            var query = _context.Products.Include(p => p.Variants).AsQueryable();

            // Якщо є пошуковий запит — фільтруємо
            if (!string.IsNullOrEmpty(search))
            {
                // Шукаємо по назві (ігноруємо регістр літер)
                query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));
            }

            var products = await query.ToListAsync();

            // Далі йде той самий код формування відповіді, що й був...
            var result = products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.Category,
                p.ImageUrl,
                MinPrice = p.Variants.Any() ? p.Variants.Min(v => v.Price) : 0,
                MaxPrice = p.Variants.Any() ? p.Variants.Max(v => v.Price) : 0,
                VariantCount = p.Variants.Count,
                Variants = p.Variants.Select(v => new { v.Id, v.Size, v.Price }).ToList() 
            });

            return Ok(result);
        }

        // GET: api/ProductsApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }
            
            return new
            {
                product.Id,
                product.Name,
                product.Description,
                product.Category,
                product.ImageUrl,
                Variants = product.Variants.Select(v => new 
                { 
                    v.Id, 
                    v.Size, 
                    v.Price 
                }).ToList()
            };
        }
    }
}