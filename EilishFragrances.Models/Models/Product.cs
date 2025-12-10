using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EilishFragrances.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } // Назва

        public string Description { get; set; } // Опис або Key Notes

        public string ImageUrl { get; set; } // Посилання на картинку

        public string Category { get; set; } // "Fragrance" або "Gift Set"

        // Зв'язок: Один продукт має багато варіантів (розмірів)
        public List<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}