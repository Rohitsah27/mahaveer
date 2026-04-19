using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MahaveerReliefAPI.Data;
using MahaveerReliefAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MahaveerReliefAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public PaymentController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("razorpay/order")]
        public async Task<IActionResult> CreateRazorpayOrder([FromBody] CreateRazorpayOrderRequest request)
        {
            var keyId = Environment.GetEnvironmentVariable("RAZORPAY_KEY_ID") ?? _config["Razorpay:KeyId"];
            var keySecret = Environment.GetEnvironmentVariable("RAZORPAY_KEY_SECRET") ?? _config["Razorpay:KeySecret"];

            if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(keySecret))
            {
                return StatusCode(500, new { message = "Razorpay keys not configured" });
            }

            if (request.Amount <= 0 || string.IsNullOrWhiteSpace(request.Receipt))
            {
                return BadRequest(new { message = "Invalid amount or receipt" });
            }

            var client = new HttpClient();
            var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{keyId}:{keySecret}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

            var payload = new
            {
                amount = (int)(request.Amount * 100),
                currency = request.Currency ?? "INR",
                receipt = request.Receipt,
                payment_capture = 1
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.razorpay.com/v1/orders", content);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new { message = "Failed to create Razorpay order", error = json });
            }

            var orderData = JsonSerializer.Deserialize<RazorpayOrderResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return Ok(new
            {
                orderId = orderData?.Id,
                amount = orderData?.Amount,
                currency = orderData?.Currency,
                receipt = orderData?.Receipt,
                keyId
            });
        }

        [HttpPost("razorpay/verify")]
        public async Task<IActionResult> VerifyRazorpayPayment([FromBody] VerifyRazorpayPaymentRequest request)
        {
            var keySecret = Environment.GetEnvironmentVariable("RAZORPAY_KEY_SECRET") ?? _config["Razorpay:KeySecret"];
            if (string.IsNullOrWhiteSpace(keySecret))
            {
                return StatusCode(500, new { message = "Razorpay key secret not configured" });
            }

            if (string.IsNullOrWhiteSpace(request.RazorpayOrderId) ||
                string.IsNullOrWhiteSpace(request.RazorpayPaymentId) ||
                string.IsNullOrWhiteSpace(request.RazorpaySignature) ||
                request.OrderId <= 0)
            {
                return BadRequest(new { message = "Missing required fields" });
            }

            var payload = $"{request.RazorpayOrderId}|{request.RazorpayPaymentId}";
            using var hmac = new HMACSHA256(Encoding.ASCII.GetBytes(keySecret));
            var generatedSignature = Convert.ToHexString(hmac.ComputeHash(Encoding.ASCII.GetBytes(payload))).ToLowerInvariant();

            if (!string.Equals(generatedSignature, request.RazorpaySignature, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Invalid signature" });
            }

            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == request.OrderId);
            if (order == null)
            {
                return NotFound(new { message = "Order not found" });
            }

            order.Status = "confirmed";
            order.PaymentMethod = "online";
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Payment verified and order confirmed",
                orderId = order.Id,
                orderNumber = order.OrderNumber
            });
        }
    }

    public class CreateRazorpayOrderRequest
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string Receipt { get; set; } = string.Empty;
    }

    public class VerifyRazorpayPaymentRequest
    {
        public int OrderId { get; set; }
        public string RazorpayOrderId { get; set; } = string.Empty;
        public string RazorpayPaymentId { get; set; } = string.Empty;
        public string RazorpaySignature { get; set; } = string.Empty;
    }

    public class RazorpayOrderResponse
    {
        public string Id { get; set; } = string.Empty;
        public int Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string Receipt { get; set; } = string.Empty;
    }
}
