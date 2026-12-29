using ProductAPI.Models;

namespace ProductAPI.Data;

public static class ProductSeedData
{
    public static Product[] GetProducts() =>
    [
        new() { Title = "Essence Mascara", Description = "Volumizing mascara for everyday use.", Category = "beauty", Price = 9.99m, Stock = 99, Thumbnail = "https://cdn.dummyjson.com/product-images/1/thumbnail.jpg" },
        new() { Title = "Eyeshadow Palette", Description = "A palette with a range of wearable shades.", Category = "beauty", Price = 19.99m, Stock = 34, Thumbnail = "https://cdn.dummyjson.com/product-images/2/thumbnail.jpg" },
        new() { Title = "Powder Canister", Description = "A compact powder canister.", Category = "beauty", Price = 14.99m, Stock = 50, Thumbnail = "https://cdn.dummyjson.com/product-images/3/thumbnail.jpg" },
        new() { Title = "Red Lipstick", Description = "Smooth red lipstick.", Category = "beauty", Price = 12.99m, Stock = 75, Thumbnail = "https://cdn.dummyjson.com/product-images/4/thumbnail.jpg" },
        new() { Title = "Essence Make-up", Description = "A lightweight make-up product.", Category = "beauty", Price = 8.99m, Stock = 42, Thumbnail = "https://cdn.dummyjson.com/product-images/5/thumbnail.jpg" },
        new() { Title = "Calvin Klein CK One", Description = "Fresh unisex fragrance.", Category = "fragrances", Price = 49.99m, Stock = 20, Thumbnail = "https://cdn.dummyjson.com/product-images/6/thumbnail.jpg" },
        new() { Title = "Chanel Coco Noir", Description = "Elegant fragrance.", Category = "fragrances", Price = 129.99m, Stock = 8, Thumbnail = "https://cdn.dummyjson.com/product-images/7/thumbnail.jpg" },
        new() { Title = "Dior J'adore", Description = "Floral fragrance.", Category = "fragrances", Price = 89.99m, Stock = 15, Thumbnail = "https://cdn.dummyjson.com/product-images/8/thumbnail.jpg" }
    ];
}
