using System.Text.Json.Serialization;

namespace Lab2.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [JsonIgnore] // Важно: игнорируем при сериализации

        public ICollection<Product> Products { get; set; } = new List<Product>();

        public void AddProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (!Products.Any(p => p.Id == product.Id))
            {
                Products.Add(product);
            }
        }

        public void RemoveProduct(int productId)
        {
            var product = Products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                Products.Remove(product);
            }
        }

        public int GetActiveProductsCount() =>
            Products.Count(p => p.IsActive);

        public decimal GetTotalCategoryValue() =>
            Products.Where(p => p.IsActive).Sum(p => p.Price * p.StockQuantity);
    }
}