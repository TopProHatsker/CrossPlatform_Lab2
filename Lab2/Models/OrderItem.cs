using System.Text.Json.Serialization;

namespace Lab2.Models
{
    public class OrderItem
    {
        public int Id { get; set; } // Первичный ключ
        public int OrderId { get; set; } // Внешний ключ

        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        [JsonIgnore]
        public Order? Order { get; set; }

        [JsonIgnore]
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}