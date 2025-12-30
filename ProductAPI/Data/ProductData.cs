using ProductAPI.Models;

namespace ProductAPI.Data
{
    public static class ProductData
    {
        public static List<Product> Products { get; } = new();
        public static int NextId = 1;

        static ProductData()
        {
            Products.AddRange(new[]
            {
                new Product { Id = NextId++, Name = "Keyboard", Price = 100, Quantity = 10 },
                new Product { Id = NextId++, Name = "Mouse", Price = 50, Quantity = 25 }
            });
        }
    }
}
