namespace WebApplication1.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        // One product can have many orders
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
