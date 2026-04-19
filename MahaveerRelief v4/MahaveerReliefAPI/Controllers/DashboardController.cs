using MahaveerReliefAPI.Data;
using MahaveerReliefAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MahaveerReliefAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/dashboard/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var products = await _context.Products.ToListAsync();
                
                // Calculate basic stats
                var totalProducts = products.Count;
                var totalRevenue = products.Sum(p => p.Price * p.Stock);
                var activeProducts = products.Count(p => p.Status == "active");
                var inactiveProducts = products.Count(p => p.Status == "inactive");
                var lowStockProducts = products.Count(p => p.Stock < 10);
                var outOfStockProducts = products.Count(p => p.Stock == 0);
                
                // Calculate average price
                var averagePrice = totalProducts > 0 ? products.Average(p => p.Price) : 0;
                
                // Calculate category distribution
                var categoryStats = products
                    .GroupBy(p => p.Category)
                    .Select(g => new
                    {
                        Category = g.Key,
                        Count = g.Count(),
                        ActiveCount = g.Count(p => p.Status == "active"),
                        TotalValue = g.Sum(p => p.Price * p.Stock)
                    })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                // Calculate revenue by category
                var revenueByCategory = products
                    .GroupBy(p => p.Category)
                    .Select(g => new
                    {
                        Category = g.Key,
                        Revenue = g.Sum(p => p.Price * p.Stock),
                        Percentage = totalRevenue > 0 ? (g.Sum(p => p.Price * p.Stock) / totalRevenue) * 100 : 0
                    })
                    .OrderByDescending(x => x.Revenue)
                    .ToList();

                // For demo purposes - simulate orders and customers based on products
                // In a real application, you would have separate Orders and Customers tables
                var totalOrders = totalProducts * 5; // Simulated
                var totalCustomers = totalProducts * 35; // Simulated
                var revenueChange = totalProducts > 0 ? 12.5 : 0; // Simulated growth percentage
                var ordersChange = totalProducts > 0 ? 8.2 : 0; // Simulated growth percentage

                var stats = new
                {
                    // Basic Stats
                    TotalRevenue = Math.Round(totalRevenue, 2),
                    TotalOrders = totalOrders,
                    TotalProducts = totalProducts,
                    TotalCustomers = totalCustomers,
                    
                    // Growth Stats
                    RevenueChange = revenueChange,
                    OrdersChange = ordersChange,
                    ProductsChange = -2.1, // Simulated
                    CustomersChange = 5.7, // Simulated
                    
                    // Product Status
                    ActiveProducts = activeProducts,
                    InactiveProducts = inactiveProducts,
                    LowStockProducts = lowStockProducts,
                    OutOfStockProducts = outOfStockProducts,
                    
                    // Financial Stats
                    AveragePrice = Math.Round(averagePrice, 2),
                    TotalInventoryValue = Math.Round(totalRevenue, 2),
                    
                    // Category Distribution
                    CategoryStats = categoryStats,
                    RevenueByCategory = revenueByCategory,
                    
                    // Performance Metrics
                    InventoryTurnover = totalProducts > 0 ? Math.Round((double)totalOrders / totalProducts, 2) : 0,
                    StockCoverage = totalOrders > 0 ? Math.Round((double)totalProducts / totalOrders * 30, 2) : 0 // days
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // GET: api/dashboard/recent-orders
        [HttpGet("recent-orders")]
        public async Task<IActionResult> GetRecentOrders()
        {
            try
            {
                var products = await _context.Products
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(10)
                    .ToListAsync();

                // Simulate recent orders based on products
                // In a real application, you would have a separate Orders table
                var recentOrders = products.Select((product, index) => new
                {
                    Id = $"ORD-{1000 + index}",
                    Customer = GetRandomCustomerName(index),
                    Date = DateTime.UtcNow.AddDays(-index).ToString("yyyy-MM-dd"),
                    Amount = Math.Round(product.Price * (new Random().Next(1, 4)), 2), // Random quantity 1-3
                    Status = GetRandomOrderStatus(index),
                    ProductName = product.Name,
                    ProductCategory = product.Category
                }).ToList();

                return Ok(recentOrders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // GET: api/dashboard/sales-trend
        [HttpGet("sales-trend")]
        public async Task<IActionResult> GetSalesTrend([FromQuery] int days = 30)
        {
            try
            {
                var products = await _context.Products.ToListAsync();
                
                // Generate sales trend data for the last N days
                var salesTrend = new List<object>();
                var random = new Random();
                
                for (int i = days - 1; i >= 0; i--)
                {
                    var date = DateTime.UtcNow.AddDays(-i);
                    var dailyRevenue = products.Sum(p => 
                        p.Price * p.Stock * (decimal)(random.NextDouble() * 0.1) // Simulate daily sales
                    );
                    
                    salesTrend.Add(new
                    {
                        Date = date.ToString("yyyy-MM-dd"),
                        Revenue = Math.Round(dailyRevenue, 2),
                        Orders = random.Next(5, 50), // Simulated daily orders
                        Customers = random.Next(3, 30) // Simulated daily customers
                    });
                }

                return Ok(salesTrend);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // GET: api/dashboard/top-products
        [HttpGet("top-products")]
        public async Task<IActionResult> GetTopProducts([FromQuery] int count = 5)
        {
            try
            {
                var topProducts = await _context.Products
                    .OrderByDescending(p => p.Price * p.Stock) // Sort by potential revenue
                    .Take(count)
                    .Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Category,
                        p.Price,
                        p.Stock,
                        p.Status,
                        PotentialRevenue = p.Price * p.Stock,
                        p.ImageUrl
                    })
                    .ToListAsync();

                return Ok(topProducts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // GET: api/dashboard/low-stock
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockProducts([FromQuery] int threshold = 10)
        {
            try
            {
                var lowStockProducts = await _context.Products
                    .Where(p => p.Stock <= threshold && p.Status == "active")
                    .OrderBy(p => p.Stock)
                    .Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Category,
                        p.Price,
                        p.Stock,
                        p.Status,
                        p.ImageUrl,
                        Urgency = p.Stock == 0 ? "Out of Stock" : "Low Stock"
                    })
                    .ToListAsync();

                return Ok(lowStockProducts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // GET: api/dashboard/category-performance
        [HttpGet("category-performance")]
        public async Task<IActionResult> GetCategoryPerformance()
        {
            try
            {
                var categoryPerformance = await _context.Products
                    .GroupBy(p => p.Category)
                    .Select(g => new
                    {
                        Category = g.Key,
                        ProductCount = g.Count(),
                        ActiveProducts = g.Count(p => p.Status == "active"),
                        TotalStock = g.Sum(p => p.Stock),
                        AveragePrice = g.Average(p => p.Price),
                        TotalValue = g.Sum(p => p.Price * p.Stock),
                        LowStockCount = g.Count(p => p.Stock < 10)
                    })
                    .OrderByDescending(x => x.TotalValue)
                    .ToListAsync();

                return Ok(categoryPerformance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // GET: api/dashboard/quick-stats
        [HttpGet("quick-stats")]
        public async Task<IActionResult> GetQuickStats()
        {
            try
            {
                var products = await _context.Products.ToListAsync();
                
                var quickStats = new
                {
                    TotalProducts = products.Count,
                    ActiveProducts = products.Count(p => p.Status == "active"),
                    TotalRevenue = Math.Round(products.Sum(p => p.Price * p.Stock), 2),
                    LowStockAlerts = products.Count(p => p.Stock < 10 && p.Status == "active"),
                    TopCategory = products
                        .GroupBy(p => p.Category)
                        .OrderByDescending(g => g.Count())
                        .FirstOrDefault()?.Key ?? "No categories",
                    RecentProducts = products
                        .OrderByDescending(p => p.CreatedAt)
                        .Take(5)
                        .Count()
                };

                return Ok(quickStats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // Helper methods for simulated data
        private string GetRandomCustomerName(int index)
        {
            var firstNames = new[] { "John", "Jane", "Bob", "Alice", "Charlie", "Diana", "Eve", "Frank", "Grace", "Henry" };
            var lastNames = new[] { "Doe", "Smith", "Johnson", "Brown", "Wilson", "Davis", "Miller", "Taylor", "Anderson", "Thomas" };
            
            var random = new Random();
            return $"{firstNames[index % firstNames.Length]} {lastNames[random.Next(lastNames.Length)]}";
        }

        private string GetRandomOrderStatus(int index)
        {
            var statuses = new[] { "completed", "pending", "completed", "cancelled" };
            return statuses[index % statuses.Length];
        }
    }
}