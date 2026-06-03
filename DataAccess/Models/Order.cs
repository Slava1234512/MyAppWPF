namespace DataAccess.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int ClientId { get; set; }
        public string DeliveryAddress { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? IssuedAt { get; set; }

        // Навигационные свойства
        public virtual Product Product { get; set; } = null!;
        public virtual Client Client { get; set; } = null!;
    }
}
