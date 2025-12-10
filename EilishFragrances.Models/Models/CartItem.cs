namespace EilishFragrances.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public int VariantId { get; set; } 
        public string ProductName { get; set; }
        public string Size { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }

        // Властивість для підрахунку суми по цьому рядку
        public decimal Total => Price * Quantity;
    }
}