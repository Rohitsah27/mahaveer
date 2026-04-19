// Controllers/OrderController.cs
using MahaveerReliefAPI.Data;
using MahaveerReliefAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MahaveerReliefAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Create new order
        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder([FromBody] Order order)
        {
            Console.WriteLine($"Received order request");
            
            if (order == null)
            {
                Console.WriteLine("Order is null");
                return BadRequest(new { message = "Order is null" });
            }

            try
            {
                // ✅ Generate order number 
                order.OrderNumber = Order.GenerateOrderNumber();
                order.CreatedAt = DateTime.UtcNow;
                order.UpdatedAt = DateTime.UtcNow;

                // ✅ Manual validation
                var validationErrors = new List<string>();
                
                if (string.IsNullOrEmpty(order.CustomerEmail))
                    validationErrors.Add("Customer email is required");
                
                if (string.IsNullOrEmpty(order.CustomerName))
                    validationErrors.Add("Customer name is required");
                
                if (string.IsNullOrEmpty(order.CustomerPhone))
                    validationErrors.Add("Customer phone is required");
                
                if (string.IsNullOrEmpty(order.ShippingAddress))
                    validationErrors.Add("Shipping address is required");
                
                if (string.IsNullOrEmpty(order.PaymentMethod))
                    validationErrors.Add("Payment method is required");

                if (validationErrors.Any())
                    return BadRequest(new { message = "Validation failed", errors = validationErrors });

                Console.WriteLine($"Creating order: {order.OrderNumber} for {order.CustomerEmail}");

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Order created successfully: {order.OrderNumber}");

                return Ok(new
                {
                    message = "Order created successfully!",
                    orderId = order.Id,
                    orderNumber = order.OrderNumber,
                    order
                });
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"Database error: {dbEx.Message}");
                Console.WriteLine($"Inner exception: {dbEx.InnerException?.Message}");
                return StatusCode(500, new { message = "Database error", error = dbEx.InnerException?.Message ?? dbEx.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating order: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Get all orders
        [HttpGet("get")]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var orders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Get order by ID
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                    return NotFound(new { message = "Order not found" });

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Update order status
        [HttpPut("update-status/{id}")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
        {
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                    return NotFound(new { message = "Order not found" });

                var validStatuses = new[] { "pending", "confirmed", "shipped", "delivered", "cancelled" };
                if (request.Status == null || !validStatuses.Contains(request.Status.ToLower()))
                    return BadRequest(new { message = "Invalid order status" });

                order.Status = request.Status.ToLower();
                order.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Order status updated successfully!",
                    order
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Delete order
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                    return NotFound(new { message = "Order not found" });

                _context.OrderItems.RemoveRange(order.OrderItems);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Order deleted successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Get orders by status
        [HttpGet("status/{status}")]
        public async Task<IActionResult> GetOrdersByStatus(string status)
        {
            try
            {
                var orders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .Where(o => o.Status == status.ToLower())
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Get orders statistics
        [HttpGet("statistics")]
        public async Task<IActionResult> GetOrderStatistics()
        {
            try
            {
                var totalOrders = await _context.Orders.CountAsync();
                var pendingOrders = await _context.Orders.CountAsync(o => o.Status == "pending");
                var confirmedOrders = await _context.Orders.CountAsync(o => o.Status == "confirmed");
                var shippedOrders = await _context.Orders.CountAsync(o => o.Status == "shipped");
                var deliveredOrders = await _context.Orders.CountAsync(o => o.Status == "delivered");
                var totalRevenue = await _context.Orders
                    .Where(o => o.Status == "delivered")
                    .SumAsync(o => o.Total);

                return Ok(new
                {
                    totalOrders,
                    pendingOrders,
                    confirmedOrders,
                    shippedOrders,
                    deliveredOrders,
                    totalRevenue
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }

    public class UpdateOrderStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }
}