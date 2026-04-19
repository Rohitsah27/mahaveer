using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace dotnet_smrs_web_app.Controllers
{

[Route("CustomerReport")]
public class CustomerReportController : Controller
{
        private readonly AppDbContext _db;

        public CustomerReportController(AppDbContext db)
        {
            _db = db;
        }

        // Main Report Page
         [HttpGet("")]
    [HttpGet("Index")]
public IActionResult Index(
    string name = "",
    string phone = "",
    string state = "",
    string city = "",
    string pin = "",
    int page = 1,
    int pageSize = 20)

        {
            try
            {
                // Get all customers with UserType = "3" (customers)
                var query = _db.PatientMasters.Where(x => x.UserType == "3").AsQueryable();

                // Apply search filters
                query = ApplySearchFilters(query, name, phone, state, city, pin);

                // Get total count for pagination
                var totalCount = query.Count();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                // Apply pagination
                var customers = query
                    .OrderByDescending(p => p.CreationDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Get states for dropdown
                var states = _db.AllStates.ToList();
                ViewBag.States = states;

                // Get cities for selected state
                ViewBag.Cities = GetCitiesForState(state);

                // Pagination info
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalCount = totalCount;

                // Store search parameters for form
                StoreSearchParameters(name, phone, state, city, pin, page);

                return View(customers);
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Error in CustomerReport Index: {ex.Message}");
                
                // Return empty list on error
                ViewBag.States = _db.AllStates.ToList();
                ViewBag.Cities = new List<AllCity>();
                return View(new List<PatientMaster>());
            }
        }

        // Get Cities for State (AJAX call)
        [HttpGet("GetCities")]
        public JsonResult GetCities(string stateCode)
        {
            try
            {
                if (string.IsNullOrEmpty(stateCode))
                {
                    return Json(new List<object>());
                }

                var cities = _db.AllCities
                    .AsEnumerable()
                    .Where(c => c.state_code?.ToString() == stateCode)
                    .ToList();

                var result = cities.Select(c => new
                {
                    code = c.city_code?.ToString() ?? "",
                    name = c.city_name?.ToString() ?? ""
                }).ToList();

                return Json(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetCities: {ex.Message}");
                return Json(new List<object>());
            }
        }

        // Download Report as CSV
        [HttpGet("DownloadReport")]
        public IActionResult DownloadReport(string name = "", string phone = "", string state = "", 
                                          string city = "", string pin = "")
        {
            try
            {
                // Get filtered customers
                var query = _db.PatientMasters.Where(x => x.UserType == "3").AsQueryable();
                query = ApplySearchFilters(query, name, phone, state, city, pin);

                var customers = query
                    .OrderByDescending(p => p.CreationDate)
                    .ToList();

                // Create CSV content
                var csvContent = GenerateCsvContent(customers);

                // Return CSV file
                var bytes = System.Text.Encoding.UTF8.GetBytes(csvContent);
                return File(bytes, "text/csv", $"Customer_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DownloadReport: {ex.Message}");
                TempData["ErrorMessage"] = "Error generating report. Please try again.";
                return RedirectToAction("Index");
            }
        }

        #region Private Helper Methods

        private IQueryable<PatientMaster> ApplySearchFilters(IQueryable<PatientMaster> query, 
            string name, string phone, string state, string city, string pin)
        {
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(p => p.Name != null && p.Name.Contains(name));
            }

            if (!string.IsNullOrEmpty(phone))
            {
                query = query.Where(p => p.Phone != null && p.Phone.Contains(phone));
            }

            if (!string.IsNullOrEmpty(state))
            {
                query = query.Where(p => p.State == state);
            }

            if (!string.IsNullOrEmpty(city))
            {
                query = query.Where(p => p.City == city);
            }

            if (!string.IsNullOrEmpty(pin))
            {
                query = query.Where(p => p.Pin != null && p.Pin.Contains(pin));
            }

            return query;
        }


        
        private List<AllCity> GetCitiesForState(string stateCode)
        {
            if (string.IsNullOrEmpty(stateCode))
            {
                return new List<AllCity>();
            }

            return _db.AllCities
                .AsEnumerable()
                .Where(c => c.state_code?.ToString() == stateCode)
                .ToList();
        }

        private void StoreSearchParameters(string name, string phone, string state, 
                                         string city, string pin, int page)
        {
            ViewBag.SearchName = name;
            ViewBag.SearchPhone = phone;
            ViewBag.SearchState = state;
            ViewBag.SearchCity = city;
            ViewBag.SearchPin = pin;
            ViewBag.CurrentPage = page;
        }

        private string GenerateCsvContent(List<PatientMaster> customers)
        {
            var csv = new System.Text.StringBuilder();
            
            // Header
            csv.AppendLine("Name,Phone,Email,State,Pin,City,Address,GST No,Rating,Status");
            
            // Data rows
            foreach (var customer in customers)
            {
                // Get state name
                var stateName = _db.AllStates
                    .FirstOrDefault(s => s.state_code == customer.State)?.state_name ?? customer.State;
                
                // Get city name
                var cityName = _db.AllCities
                    .FirstOrDefault(c => c.city_code == customer.City)?.city_name ?? customer.City;
                
                // Escape quotes in address
                var safeAddress = customer.Address?.Replace("\"", "\"\"") ?? "";
                
                csv.AppendLine($"\"{customer.Name ?? ""}\"," +
                              $"\"{customer.Phone ?? ""}\"," +
                              $"\"{customer.Email ?? ""}\"," +
                              $"\"{stateName}\"," +
                              $"\"{customer.Pin ?? ""}\"," +
                              $"\"{cityName}\"," +
                              $"\"{safeAddress}\"," +
                              $"\"{customer.GSTNo ?? ""}\"," +
                              $"\"{customer.Rating ?? ""}\"," +
                              $"\"{customer.Status ?? ""}\"");
            }
            
            return csv.ToString();
        }

        #endregion
    }
}