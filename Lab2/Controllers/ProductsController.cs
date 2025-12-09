using Lab2.Data;
using Lab2.DTOs;
using Lab2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;

        public ProductsController(IProductRepository repository)
        {
            _repository = repository;
        }

        //// GET: api/products
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        //{
        //    var products = await _repository.GetAllAsync();
        //    return Ok(products);
        //}

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _repository.GetAllAsync();

            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CreatedDate = p.CreatedDate,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
            });

            return Ok(productDtos);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        /*
        // PUT: api/products/5
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product product)
        {
            if (id != product.Id)
                return BadRequest();

            var existing = _repository.GetById(id);
            if (existing == null)
                return NotFound();

            _repository.Update(product);
            _repository.SaveChanges();

            return NoContent();
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _repository.GetById(id);
            if (product == null)
                return NotFound();

            _repository.Delete(id);
            _repository.SaveChanges();

            return NoContent();
        }

        // Дополнительные запросы с LINQ

        // GET: api/products/instock
        [HttpGet("instock")]
        public ActionResult<IEnumerable<Product>> GetInStockProducts()
        {
            var inStockProducts = _repository.GetAll()
                .Where(p => p.IsInStock()) // Использование бизнес-метода
                .ToList();

            return Ok(inStockProducts);
        }

        // GET: api/products/expensive/{minPrice}
        [HttpGet("expensive/{minPrice}")]
        public ActionResult<IEnumerable<Product>> GetExpensiveProducts(decimal minPrice)
        {
            var expensiveProducts = _repository.GetAll()
                .Where(p => p.Price >= minPrice)
                .OrderByDescending(p => p.Price)
                .Select(p => new { p.Name, p.Price, p.Description })
                .ToList();

            return Ok(expensiveProducts);
        }

        // GET: api/products/active
        [HttpGet("active")]
        public ActionResult<IEnumerable<Product>> GetActiveProducts()
        {
            var activeProducts = _repository.GetActiveProducts(); // Используем метод репозитория
            return Ok(activeProducts);
        }
        
         */

        //// GET: api/products/price-range?min=100&max=500
        //[HttpGet("price-range")]
        //public ActionResult<IEnumerable<Product>> GetProductsByPriceRange([FromQuery] decimal min, [FromQuery] decimal max)
        //{
        //    var products = _repository.GetProductsByPriceRange(min, max);
        //    return Ok(products);
        //}
    }
}