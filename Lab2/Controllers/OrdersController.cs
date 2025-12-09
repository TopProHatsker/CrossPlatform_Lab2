using Lab2.Data;
using Lab2.DTOs;
using Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly AppDbContext _context;
        private readonly IProductRepository _productRepository;

        public OrdersController(
            IOrderRepository orderRepository,
            AppDbContext context,
            IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _context = context;
            _productRepository = productRepository;
        }

        // GET: api/orders
        [HttpGet]
        [Authorize(Roles = "User,Admin")] // Доступно авторизованным пользователям
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var orders = await _orderRepository.GetAllAsync();
            return Ok(orders);
        }

        // GET: api/orders/5
        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")] // Доступно авторизованным пользователям
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(id);
            if (order == null)
                return NotFound();

            return Ok(order);
        }

        // POST: api/orders
        [HttpPost]
        [Authorize(Roles = "User,Admin")] // Доступно авторизованным пользователям
        public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderDto orderDto)
        {
            // Валидация
            if (orderDto == null)
                return BadRequest("Order data is required");

            if (string.IsNullOrWhiteSpace(orderDto.CustomerName))
                return BadRequest("Customer name is required");

            if (orderDto.Items == null || !orderDto.Items.Any())
                return BadRequest("Order must contain at least one item");

            // Начинаем транзакцию
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Создаем заказ
                var order = new Order
                {
                    CustomerName = orderDto.CustomerName,
                    CustomerEmail = orderDto.CustomerEmail,
                    OrderDate = DateTime.UtcNow
                };

                // Добавляем элементы заказа
                foreach (var itemDto in orderDto.Items)
                {
                    // Получаем продукт из базы
                    var product = await _productRepository.GetByIdAsync(itemDto.ProductId);
                    if (product == null)
                        return BadRequest($"Product with id {itemDto.ProductId} not found");

                    if (itemDto.Quantity <= 0)
                        return BadRequest($"Quantity must be positive for product {product.Name}");

                    if (product.StockQuantity < itemDto.Quantity)
                        return BadRequest($"Insufficient stock for product {product.Name}");

                    // Создаем элемент заказа
                    var orderItem = new OrderItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Quantity = itemDto.Quantity,
                        UnitPrice = product.Price
                    };

                    order.Items.Add(orderItem);

                    // Обновляем количество на складе
                    product.StockQuantity -= itemDto.Quantity;
                    _context.Products.Update(product);
                }

                // Сохраняем заказ
                await _orderRepository.AddAsync(order);
                await _orderRepository.SaveChangesAsync();

                // Коммитим транзакцию
                await transaction.CommitAsync();

                // Возвращаем созданный заказ
                var createdOrder = await _orderRepository.GetByIdWithItemsAsync(order.Id);
                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, createdOrder);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}