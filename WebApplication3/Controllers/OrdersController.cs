using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Repositories;
using System.Security.Claims;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ApplicationDbContext _context;

        public OrdersController(IOrderRepository orderRepository, ApplicationDbContext context)
        {
            _orderRepository = orderRepository;
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] Order orderRequest)
        {
            if (orderRequest == null) return BadRequest("Order data is missing.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);

            try
            {
                var product = _context.Products.Find(orderRequest.ProductId);
                if (product == null) return BadRequest("Product not found.");

                if (product.Stock < orderRequest.Quantity)
                {
                    return BadRequest($"Sorry, only {product.Stock} items available in stock.");
                }

                // ✅ تم التعديل: الفحص الآن يتم في جدول AppUsers
                var userExists = _context.AppUsers.Any(u => u.Id == userId);
                if (!userExists) return BadRequest("User account not found in database.");

                product.Stock -= orderRequest.Quantity;
                _context.Products.Update(product);

                var existingOrder = _context.Orders
                    .FirstOrDefault(o => o.CustomerId == userId && o.ProductId == orderRequest.ProductId);

                if (existingOrder != null)
                {
                    existingOrder.Quantity += orderRequest.Quantity;
                    existingOrder.OrderDate = DateTime.Now;
                    _context.Orders.Update(existingOrder);
                }
                else
                {
                    var finalOrder = new Order
                    {
                        ProductId = orderRequest.ProductId,
                        Quantity = orderRequest.Quantity,
                        CustomerId = userId,
                        OrderDate = DateTime.Now
                    };
                    _context.Orders.Add(finalOrder);
                }

                _context.SaveChanges();

                return Ok(new
                {
                    message = "Order placed successfully!",
                    remainingStock = product.Stock
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database Error: {ex.InnerException?.Message ?? ex.Message}");
                return StatusCode(500, new
                {
                    message = "Internal Server Error during ordering",
                    details = ex.InnerException?.Message ?? ex.Message
                });
            }
        }



        [HttpGet]
        public IActionResult GetOrders()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);

            try
            {
                var allOrders = _orderRepository.GetOrders();

                var userOrders = allOrders
                    .Where(o => ((dynamic)o).CustomerId == userId)
                    .ToList();

                return Ok(userOrders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching orders", details = ex.Message });
            }

        }

        [Authorize] // 🔐 Authentication is back!
        [HttpDelete("delete-order/{id}")]
        public IActionResult DeleteOrder(int id)
        {
            // 1. Get the current user's ID from the Token
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized(new { message = "User not identified." });

            int userId = int.Parse(userIdClaim.Value);

            // 2. Check if the order belongs to this user specifically 
            var orderExists = _context.Orders.Any(o => o.Id == id && o.CustomerId == userId);
            if (!orderExists)
            {
                return NotFound(new { message = "Order not found or you don't have permission to delete it." });
            }

            // 3. Execute the deletion process
            var result = _orderRepository.DeleteOrder(id);

            if (result)
            {
                return Ok(new { message = "Order deleted and stock updated successfully" });
            }

            return BadRequest(new { message = "An error occurred while trying to delete the order." });
        }
    }
    }
