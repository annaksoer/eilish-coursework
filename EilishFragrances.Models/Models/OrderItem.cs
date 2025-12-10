using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EilishFragrances.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        public int Quantity { get; set; } 

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceAtPurchase { get; set; }

        // Зв'язок з Замовленням
        public int OrderId { get; set; }
        public Order Order { get; set; }

        // Зв'язок з Варіантом товару
        public int ProductVariantId { get; set; }
        public ProductVariant ProductVariant { get; set; }
    }
}