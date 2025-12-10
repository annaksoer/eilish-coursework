using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EilishFragrances.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;
        
        public string Status { get; set; } = "New";

        [Required]
        public string CustomerName { get; set; } // Ім'я клієнта з форми

        [Required]
        public string CustomerEmail { get; set; } // Пошта

        [Required]
        public string CustomerPhone { get; set; } // Телефон

        public string ShippingAddress { get; set; } // Адреса доставки

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } // Загальна сума чеку

        // Список товарів у цьому замовленні
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}