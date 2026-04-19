using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace dotnet_smrs_web_app.Controllers
{
    public class DistributorReportController : Controller
    {
        private readonly AppDbContext _db;

        public DistributorReportController(AppDbContext db)
        {
            _db = db;
        }

        // Main Report Page
        public IActionResult Index(string name = "", string phone = "", string state = "", string city = "", 
                                 string pin = "", int page = 1, int pageSize = 20)
        {
            try
            {
                // Get all distributors with UserType = "2"
                var query = _db.PatientMasters.Where(x => x.UserType == "2").AsQueryable();

                // Apply search filters
                query = ApplySearchFilters(query, name, phone, state, city, pin);

                // Get total count for pagination
                var totalCount = query.Count();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                // Apply pagination
                var distributors = query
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

                return View(distributors);
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Error in DistributorReport Index: {ex.Message}");
                
                // Return empty list on error
                ViewBag.States = _db.AllStates.ToList();
                ViewBag.Cities = new List<AllCity>();
                return View(new List<PatientMaster>());
            }
        }

        // Get Cities for State (AJAX call)
        [HttpGet]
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
        [HttpGet]
        public IActionResult DownloadReport(string name = "", string phone = "", string state = "", 
                                          string city = "", string pin = "")
        {
            try
            {
                // Get filtered distributors
                var query = _db.PatientMasters.Where(x => x.UserType == "2").AsQueryable();
                query = ApplySearchFilters(query, name, phone, state, city, pin);

                var distributors = query
                    .OrderByDescending(p => p.CreationDate)
                    .ToList();

                // Create CSV content
                var csvContent = GenerateCsvContent(distributors);

                // Return CSV file
                var bytes = System.Text.Encoding.UTF8.GetBytes(csvContent);
                return File(bytes, "text/csv", $"Distributor_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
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

        private string GenerateCsvContent(List<PatientMaster> distributors)
        {
            var csv = new System.Text.StringBuilder();
            
            // Header - Distributor specific fields
            csv.AppendLine("Name,Phone,Email,State,Pin,City,Address,GST No,Aadhaar No,PAN No,Rating,Status");
            
            // Data rows
            foreach (var distributor in distributors)
            {
                // Get state name
                var stateName = _db.AllStates
                    .FirstOrDefault(s => s.state_code == distributor.State)?.state_name ?? distributor.State;
                
                // Get city name
                var cityName = _db.AllCities
                    .FirstOrDefault(c => c.city_code == distributor.City)?.city_name ?? distributor.City;
                
                // Escape quotes in address
                var safeAddress = distributor.Address?.Replace("\"", "\"\"") ?? "";
                
                csv.AppendLine($"\"{distributor.Name ?? ""}\"," +
                              $"\"{distributor.Phone ?? ""}\"," +
                              $"\"{distributor.Email ?? ""}\"," +
                              $"\"{stateName}\"," +
                              $"\"{distributor.Pin ?? ""}\"," +
                              $"\"{cityName}\"," +
                              $"\"{safeAddress}\"," +
                              $"\"{distributor.GSTNo ?? ""}\"," +
                              $"\"{distributor.AadhaarNo ?? ""}\"," +
                              $"\"{distributor.PanNo ?? ""}\"," +
                              $"\"{distributor.Rating ?? ""}\"," +
                              $"\"{distributor.Status ?? ""}\"");
            }
            
            return csv.ToString();
        }

        #endregion
    }
}