using MahaveerReliefAPI.Data;
using MahaveerReliefAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MahaveerReliefAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ✅ Upload image and save directly in client/attached_assets
        [HttpPost("upload-image")]
public async Task<IActionResult> UploadImage(IFormFile file)
{
    if (file == null || file.Length == 0)
        return BadRequest(new { message = "No file uploaded" });

    try
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var ext = Path.GetExtension(file.FileName).ToLower();

        if (!allowedExtensions.Contains(ext))
            return BadRequest(new { message = "Invalid file format" });

        var fileName = $"{Guid.NewGuid()}{ext}";

        // IMPORTANT (exact production path)
        var uploadPath = Path.Combine("/var/www/mahaveer-relief/frontend", "attached_assets");

        if (!Directory.Exists(uploadPath))
        {
            Console.WriteLine($"📁 Directory {uploadPath} not found, using content root fallback.");
            uploadPath = Path.Combine(_environment.ContentRootPath, "..", "client", "attached_assets");
        }

        if (!Directory.Exists(uploadPath))
        {
            Console.WriteLine($"📁 Creating directory: {uploadPath}");
            Directory.CreateDirectory(uploadPath);
        }

        var fullPath = Path.Combine(uploadPath, fileName);
        Console.WriteLine($"📤 Attempting to upload to: {fullPath}");

        using (var fs = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(fs);
        }
        
        Console.WriteLine($"✅ Successfully uploaded to: {fullPath}");

        // Return URL usable by React
        return Ok(new
        {
            imageUrl = $"/attached_assets/{fileName}"
        });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ UPLOAD ERROR: {ex.Message}");
        Console.WriteLine($"❌ STACK TRACE: {ex.StackTrace}");
        return StatusCode(500, new { message = "Upload failed", error = ex.Message });
    }
}


        // ✅ Add Product
        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            if (product == null)
                return BadRequest(new { message = "Product is null" });

            if (string.IsNullOrEmpty(product.Name))
                return BadRequest(new { message = "Product name is required" });

            if (string.IsNullOrEmpty(product.Category))
                return BadRequest(new { message = "Category is required" });

            if (string.IsNullOrEmpty(product.Description))
                return BadRequest(new { message = "Description is required" });

            try
            {
                if (string.IsNullOrEmpty(product.Status))
                    product.Status = "active";

                if (product.CreatedAt == DateTime.MinValue)
                    product.CreatedAt = DateTime.UtcNow;

                if (string.IsNullOrEmpty(product.ImageUrl))
                    product.ImageUrl = "/attached_assets/default-product.jpg";

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Product added successfully!",
                    productId = product.Id,
                    product
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ DATABASE ERROR: {ex.Message}");
                if (ex.InnerException != null) Console.WriteLine($"   Inner: {ex.InnerException.Message}");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Get All Products
        [HttpGet("get")]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var products = await _context.Products
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ DATABASE ERROR: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Get Product by ID
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                    return NotFound(new { message = "Product not found" });

                return Ok(product);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ DATABASE ERROR: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Update Product
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product updatedProduct)
        {
            if (updatedProduct == null)
                return BadRequest(new { message = "Product is null" });

            try
            {
                var existingProduct = await _context.Products.FindAsync(id);
                if (existingProduct == null)
                    return NotFound(new { message = "Product not found" });

                // Allow updating name, price, category, description, imageUrl, stock, status
                if (!string.IsNullOrEmpty(updatedProduct.Name))
                    existingProduct.Name = updatedProduct.Name;
                
                existingProduct.Price = updatedProduct.Price;
                
                if (!string.IsNullOrEmpty(updatedProduct.Category))
                    existingProduct.Category = updatedProduct.Category;
                
                if (!string.IsNullOrEmpty(updatedProduct.Description))
                    existingProduct.Description = updatedProduct.Description;
                
                if (!string.IsNullOrEmpty(updatedProduct.ImageUrl))
                    existingProduct.ImageUrl = updatedProduct.ImageUrl;
                
                existingProduct.Stock = updatedProduct.Stock;
                
                if (!string.IsNullOrEmpty(updatedProduct.Status))
                    existingProduct.Status = updatedProduct.Status;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Product updated successfully!",
                    product = existingProduct
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ DATABASE ERROR: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Delete Product
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var existingProduct = await _context.Products.FindAsync(id);
                if (existingProduct == null)
                    return NotFound(new { message = "Product not found" });

                _context.Products.Remove(existingProduct);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Product deleted successfully!" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ DATABASE ERROR: {ex.Message}");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Search Products
        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrEmpty(searchTerm))
                {
                    var allProducts = await _context.Products.ToListAsync();
                    return Ok(allProducts);
                }

                var products = await _context.Products
                    .Where(p => p.Name.Contains(searchTerm) || p.Category.Contains(searchTerm))
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Get Products by Category
        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetProductsByCategory(string category)
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.Category == category)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        // ✅ Get Products by Status
        [HttpGet("status/{status}")]
        public async Task<IActionResult> GetProductsByStatus(string status)
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.Status == status)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }
}
