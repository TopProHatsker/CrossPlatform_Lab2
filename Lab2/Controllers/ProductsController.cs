using Lab2.Data;
using Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;
        private readonly AppDbContext _context;

        public ProductsController(IProductRepository repository, AppDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        [AllowAnonymous] // Доступно всем
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _repository.GetAllAsync();
            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            product.CreatedDate = DateTime.UtcNow;
            await _repository.AddAsync(product);
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        //// PUT: api/products/5
        //[HttpPut("{id}")]
        //[Authorize(Roles = "Admin")] // Только админ
        //public async Task<IActionResult> UpdateProduct(int id, Product product)
        //{
        //    if (id != product.Id) return BadRequest();

        //    var existing = await _repository.GetByIdAsync(id);
        //    if (existing == null) return NotFound();

        //    await _repository.UpdateAsync(product);
        //    return NoContent();
        //}

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return NotFound();

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}