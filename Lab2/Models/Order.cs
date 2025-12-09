using System.Text.Json.Serialization;

namespace Lab2.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        [JsonIgnore]
        public bool IsCompleted { get; set; }

        // Метод для удобства добавления элементов
        public void AddOrderItem(OrderItem item)
        {
            item.OrderId = Id;
            Items.Add(item);
        }

        [JsonIgnore]
        public decimal TotalAmount => Items.Sum(item => item.TotalPrice);
    }
}