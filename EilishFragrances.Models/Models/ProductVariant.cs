using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EilishFragrances.Models
{
    public class ProductVariant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Size { get; set; } // "100ml", "50ml", "10ml" або "Standard Size" для наборів

        [Column(TypeName = "decimal(18,2)")] 
        public decimal Price { get; set; } // Ціна

        public int StockQuantity { get; set; } // Кількість на складі 

        // Зв'язок з головним товаром (зовнішній ключ)
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}