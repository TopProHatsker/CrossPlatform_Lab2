using System.Text.Json.Serialization;

namespace Lab2.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public int? CategoryId { get; set; }

        [JsonIgnore] // Важно: игнорируем при сериализации
        public Category? Category { get; set; }


//public void ApplyDiscount(decimal discountPercentage)
//{
//    if (discountPercentage < 0 || discountPercentage > 100)
//        throw new ArgumentException("Discount must be between 0 and 100");

//    Price = Price * (1 - discountPercentage / 100);
//}

public bool IsInStock() => StockQuantity > 0;

        public void UpdateStock(int quantity)
        {
            if (StockQuantity + quantity < 0)
                throw new InvalidOperationException("Insufficient stock");

            StockQuantity += quantity;
        }

        //public decimal CalculateValue(int quantity) => Price * quantity;
    }
}