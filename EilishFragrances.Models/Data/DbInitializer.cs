using EilishFragrances.Models;
using System.Linq;

namespace EilishFragrances.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Products.Any())
            {
                return;
            }

            // 1. Створюємо товари з описом нот 
            var p1 = new Product 
            { 
                Name = "Your Turn Eau de Parfum", 
                Description = "TOP NOTES\nBergamot Peel, Cardamom Pod, Fresh Ginger\n\nMIDDLE NOTES\nVelvet Peach Skin, Night Blooming Jasmine, Coconut Water\n\nBASE NOTES\nSandalwood Australia, Captive Musks, Upcycled SylvamberTM", 
                Category = "Fragrance", 
                ImageUrl = "/images/your_turn.png" 
            };
            
            var p2 = new Product 
            { 
                Name = "Eilish Eau de Parfum", 
                Description = "TOP NOTES\nRed Berries, Mandarin, Sugared Petals\n\nMIDDLE NOTES\nVanilla Bourbon, Soft Spices Accord, Cocoa\n\nBASE NOTES\nWarm Musk, Creamy Woods, Tonka", 
                Category = "Fragrance", 
                ImageUrl = "/images/eilish_1.png" 
            };
            
            var p3 = new Product 
            { 
                Name = "Eilish No. 2 Eau de Parfum", 
                Description = "TOP NOTES\nItalian Bergamot, Apple Blossom, Incense\n\nMIDDLE NOTES\nPapyrus, Black Pepper, Wild Wet Poppy Flower\n\nBASE NOTES\nPalo Santo, Ebony, Skin Musk", 
                Category = "Fragrance", 
                ImageUrl = "/images/eilish_2.png" 
            };
            
            var p4 = new Product 
            { 
                Name = "YOUR TURN Gift Set", 
                Description = "TOP NOTES\nBergamot Peel, Cardamom Pod, Fresh Ginger\n\nHEART NOTES\nVelvet Peach Skin, Night Blooming Jasmine, Coconut Water\n\nBASE NOTES\nSandalwood Australia, Captive Musks, Upcycled SylvamberTM", 
                Category = "Set", 
                ImageUrl = "/images/set_your_turn.png" 
            };
            
            var p5 = new Product 
            { 
                Name = "Eilish Gift Set", 
                Description = "TOP NOTES\nRed Berries, Mandarin, Sugared Petals\n\nMIDDLE NOTES\nVanilla, Soft Spices, Cocoa\n\nBASE NOTES\nWarm Musk, Creamy Woods, Tonka Beans", 
                Category = "Set", 
                ImageUrl = "/images/set_1.png" 
            };
            
            var p6 = new Product 
            { 
                Name = "Eilish No. 2 Gift Set", 
                Description = "TOP NOTES\nItalian Bergamot, Apple Blossom, Incense\n\nMIDDLE NOTES\nPapyrus, Black Pepper, Wild Poppy Flower\n\nBASE NOTES\nPalo Santo, Ebony, Skin Musk", 
                Category = "Set", 
                ImageUrl = "/images/set_2.png" 
            };

            context.Products.AddRange(p1, p2, p3, p4, p5, p6);
            context.SaveChanges();

            // 2. Варіанти (розміри) та ціни
            
            // Your Turn
            context.ProductVariants.AddRange(
                new ProductVariant { ProductId = p1.Id, Size = "10ml", Price = 30.00m },
                new ProductVariant { ProductId = p1.Id, Size = "30ml", Price = 50.00m },
                new ProductVariant { ProductId = p1.Id, Size = "50ml", Price = 70.00m },
                new ProductVariant { ProductId = p1.Id, Size = "100ml", Price = 90.00m }
            );

            // Eilish No. 1
            context.ProductVariants.AddRange(
                new ProductVariant { ProductId = p2.Id, Size = "10ml", Price = 26.00m },
                new ProductVariant { ProductId = p2.Id, Size = "30ml", Price = 42.00m },
                new ProductVariant { ProductId = p2.Id, Size = "50ml", Price = 60.00m },
                new ProductVariant { ProductId = p2.Id, Size = "100ml", Price = 78.00m }
            );

            // Eilish No. 2
            context.ProductVariants.AddRange(
                new ProductVariant { ProductId = p3.Id, Size = "10ml", Price = 26.00m },
                new ProductVariant { ProductId = p3.Id, Size = "30ml", Price = 42.00m },
                new ProductVariant { ProductId = p3.Id, Size = "50ml", Price = 60.00m },
                new ProductVariant { ProductId = p3.Id, Size = "100ml", Price = 78.00m }
            );

            // Набори (One Size)
            context.ProductVariants.Add(new ProductVariant { ProductId = p4.Id, Size = "Standard Size", Price = 95.00m });
            context.ProductVariants.Add(new ProductVariant { ProductId = p5.Id, Size = "Standard Size", Price = 82.00m });
            context.ProductVariants.Add(new ProductVariant { ProductId = p6.Id, Size = "Standard Size", Price = 76.00m });

            context.SaveChanges();
        }
    }
}