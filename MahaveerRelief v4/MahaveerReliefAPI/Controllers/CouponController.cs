using MahaveerReliefAPI.Data;
using MahaveerReliefAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MahaveerReliefAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CouponController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Create Coupon
        [HttpPost("create")]
        public async Task<IActionResult> CreateCoupon([FromBody] Coupon coupon)
        {
            if (coupon == null)
                return BadRequest(new { message = "Invalid coupon data" });

            if (string.IsNullOrEmpty(coupon.CouponCode))
                return BadRequest(new { message = "Coupon code is required" });

            // Check duplicate code
            var exists = await _context.Coupons
                .AnyAsync(c => c.CouponCode.ToLower() == coupon.CouponCode.ToLower());

            if (exists)
                return BadRequest(new { message = "Coupon code already exists" });

            coupon.CreatedAt = DateTime.UtcNow;

            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Coupon created successfully!", coupon });
        }

        // ✅ Get All Coupons
        [HttpGet("all")]
        public async Task<IActionResult> GetAllCoupons()
        {
            var coupons = await _context.Coupons
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(coupons);
        }

        // ✅ Get Single Coupon
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetCoupon(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);

            if (coupon == null)
                return NotFound(new { message = "Coupon not found" });

            return Ok(coupon);
        }

        // ✅ Update Coupon
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateCoupon(int id, [FromBody] Coupon updatedCoupon)
        {
            var coupon = await _context.Coupons.FindAsync(id);

            if (coupon == null)
                return NotFound(new { message = "Coupon not found" });

            coupon.CouponCode = updatedCoupon.CouponCode;
            coupon.DiscountType = updatedCoupon.DiscountType;
            coupon.DiscountValue = updatedCoupon.DiscountValue;
            coupon.MinOrderAmount = updatedCoupon.MinOrderAmount;
            coupon.ExpiryDate = updatedCoupon.ExpiryDate;
            coupon.Status = updatedCoupon.Status;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Coupon updated successfully!", coupon });
        }

        // ✅ Delete Coupon
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteCoupon(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);

            if (coupon == null)
                return NotFound(new { message = "Coupon not found" });

            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Coupon deleted successfully!" });
        }

        // ✅ Validate Coupon (Optional)
        [HttpPost("validate")]
        public async Task<IActionResult> ValidateCoupon([FromBody] ValidateCouponRequest request)
        {
            var coupon = await _context.Coupons
                .FirstOrDefaultAsync(c => c.CouponCode.ToLower() == request.CouponCode.ToLower());

            if (coupon == null)
                return BadRequest(new { message = "Invalid coupon code" });

            if (coupon.Status != "active")
                return BadRequest(new { message = "Coupon is inactive" });

            if (coupon.ExpiryDate < DateTime.UtcNow)
                return BadRequest(new { message = "Coupon expired" });

            if (request.OrderAmount < coupon.MinOrderAmount)
                return BadRequest(new { message = $"Minimum order amount is ₹{coupon.MinOrderAmount}" });

            return Ok(new
            {
                message = "Valid coupon",
                discountType = coupon.DiscountType,
                discountValue = coupon.DiscountValue
            });
        }
    }

    public class ValidateCouponRequest
    {
        public string CouponCode { get; set; } = string.Empty;
        public decimal OrderAmount { get; set; }
    }
}
