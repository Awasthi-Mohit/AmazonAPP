namespace AmazonAPP.Models
{
    public class Product
    {
        
            public int Id { get; set; }

            public string Name { get; set; } = null!;

            public string? Description { get; set; }

            public decimal Price { get; set; }

            public int StockQuantity { get; set; }

            public bool IsActive { get; set; } = true;

            // Foreign Key
            public int CategoryId { get; set; }
            public Category Category { get; set; } = null!;

            // Navigation
            public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        

    }
}
