namespace AmazonAPP.Models
{
    public class ProductImage
    {
        public int ProductImageId { get; set; }

        public string ImageUrl { get; set; } = null!;

        public bool IsPrimary { get; set; } = false;

        // Foreign Key
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
