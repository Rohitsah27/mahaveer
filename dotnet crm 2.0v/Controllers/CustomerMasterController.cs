using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Dapper;
using Microsoft.Data.SqlClient;

namespace dotnet_smrs_web_app.Controllers
{
    public class CustomerMasterController : Controller
    {
        private readonly AppDbContext _db;

        public CustomerMasterController(AppDbContext db)
        {
            _db = db;
        }

        // LIST
        public IActionResult Index()
        {
            var customers = _db.PatientMasters
                               .Where(x => x.UserType != null && x.UserType.Trim() == "3")
                               .ToList();

            ViewBag.States = _db.AllStates.ToList();
            return View(customers);
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(PatientMaster model)
        {
            model.UserType = "3";     // ✅ CUSTOMER
            model.CreationDate = DateTime.Now;
            model.Status ??= "Active";

            _db.PatientMasters.Add(model);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT - GET
        public IActionResult Edit(int id)
        {
            var customer = _db.PatientMasters
                              .FirstOrDefault(x => x.CustomerId == id && x.UserType == "3");

            if (customer == null) return NotFound();

            ViewBag.States = _db.AllStates.ToList();
            return View(customer);
        }

        // EDIT - POST
        [HttpPost]
        public IActionResult Edit(PatientMaster model)
        {
            var existing = _db.PatientMasters
                              .FirstOrDefault(x => x.CustomerId == model.CustomerId && x.UserType == "3");

            if (existing == null) return NotFound();

            existing.Name = model.Name;
            existing.Phone = model.Phone;
            existing.Email = model.Email;
            existing.Address = model.Address;
            existing.State = model.State;
            existing.City = model.City;
            existing.Pin = model.Pin;
            existing.GSTNo = model.GSTNo;
            existing.postoffice = model.postoffice;
            existing.village = model.village;
            existing.Status = model.Status;
            existing.AadhaarNo = model.AadhaarNo;
            existing.PanNo = model.PanNo;

            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var customer = _db.PatientMasters
                              .FirstOrDefault(x => x.CustomerId == id && x.UserType == "3");

            if (customer != null)
            {
                _db.PatientMasters.Remove(customer);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult GetCities(string stateCode)
        {
            if (string.IsNullOrEmpty(stateCode))
            {
                return Json(new List<object>());
            }

            try
            {
                var cities = _db.AllCities
                                .AsEnumerable()
                                .Where(c => c.state_code?.ToString() == stateCode)
                                .ToList();

                return Json(cities.Select(c => new
                {
                    code = c.city_code?.ToString() ?? "",
                    name = c.city_name?.ToString() ?? ""
                }));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetCities: {ex.Message}");
                return Json(new List<object>());
            }
        }

        [HttpGet]
        public JsonResult SearchPincodes(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm) || searchTerm.Length < 3)
            {
                return Json(new List<object>());
            }

            try
            {
                using (var connection = new Microsoft.Data.SqlClient.SqlConnection(_db.Database.GetConnectionString()))
                {
                    var sql = @"
                        SELECT TOP 10 
                            pincode,
                            officename
                        FROM [Pin$] 
                        WHERE CAST(pincode AS NVARCHAR(20)) LIKE @SearchTerm + '%' 
                        ORDER BY pincode";

                    var pincodes = connection.Query<(double pincode, string officename)>(sql, new { SearchTerm = searchTerm })
                        .Select(x => new
                        {
                            pincode = x.pincode.ToString(),
                            officename = x.officename ?? ""
                        })
                        .ToList();

                    return Json(pincodes);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SearchPincodes: {ex.Message}");
                return Json(new List<object>());
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetAddressByPincode(string pincode)
        {
            if (string.IsNullOrEmpty(pincode) || pincode.Length != 6)
            {
                return Json(new { success = false, message = "Invalid Pincode" });
            }

            try
            {
                using (var client = new HttpClient())
                {
                    // Using external API for Indian Pincodes
                    var response = await client.GetAsync($"https://api.postalpincode.in/pincode/{pincode}");
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        // Parse JSON using System.Text.Json
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var data = JsonSerializer.Deserialize<List<PincodeResponse>>(content, options);

                        if (data != null && data.Count > 0 && data[0].Status == "Success")
                        {
                            var postOffices = data[0].PostOffice;
                            if (postOffices != null && postOffices.Count > 0)
                            {
                                var firstEntry = postOffices[0];
                                string stateName = firstEntry.State;
                                string cityName = firstEntry.District;

                                // Find matching state code from our local DB for the dropdown
                                var state = _db.AllStates.FirstOrDefault(s => s.state_name != null && s.state_name.ToLower() == stateName.ToLower());

                                // Find matching city code from our local DB for the dropdown
                                var city = _db.AllCities.FirstOrDefault(c => c.city_name != null && c.city_name.ToLower() == cityName.ToLower());

                                return Json(new
                                {
                                    success = true,
                                    pincode = pincode,
                                    postOffices = postOffices.Select(po => po.Name).ToList(),
                                    city = cityName,
                                    cityCode = city?.city_code,
                                    state = stateName,
                                    stateCode = state?.state_code
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAddressByPincode: {ex.Message}");
            }

            return Json(new { success = false, message = "Data not found" });
        }

        // Helper classes for API response
        private class PincodeResponse
        {
            public string Message { get; set; }
            public string Status { get; set; }
            public List<PostOfficeDetails> PostOffice { get; set; }
        }

        private class PostOfficeDetails
        {
            public string Name { get; set; }
            public string District { get; set; }
            public string State { get; set; }
        }
    }
}
