namespace DataAccess.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Manufacturer { get; set; } = null!;
        public string Supplier { get; set; } = null!;
        public string Category { get; set; } = null!;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public float Discount { get; set; }
    }
}
