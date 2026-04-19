using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using Dapper;

namespace dotnet_smrs_web_app.Controllers
{
    public class PatientMasterController : Controller
    {
        private readonly AppDbContext _db;

        public PatientMasterController(AppDbContext db)
        {
            _db = db;
        }

        // LIST
        public IActionResult Index()
        {
            var model = _db.PatientMasters
                           .Where(x => x.UserType != null && x.UserType.Trim() == "1")
                           .ToList();

            var states = _db.AllStates.ToList();
            ViewBag.States = states;
            return View(model);
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(PatientMaster model)
        {
            model.CreationDate = DateTime.Now;
            model.UserType = "1";
            model.Status = string.IsNullOrEmpty(model.Status) ? "Active" : model.Status;

            _db.PatientMasters.Add(model);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT PAGE - GET
        public IActionResult Edit(int id)
        {
            var patient = _db.PatientMasters.Find(id);
            if (patient == null)
            {
                return NotFound();
            }

            var states = _db.AllStates.ToList();
            ViewBag.States = states;
            
            // Get cities for the selected state
            if (!string.IsNullOrEmpty(patient.State))
            {
                var cities = _db.AllCities
                    .AsEnumerable()
                    .Where(c => c.state_code?.ToString() == patient.State)
                    .ToList();
                ViewBag.Cities = cities;
            }
            else
            {
                ViewBag.Cities = new List<AllCity>();
            }

            return View(patient);
        }

        // UPDATE - POST
        [HttpPost]
        public IActionResult Edit(PatientMaster model)
        {
            if (ModelState.IsValid)
            {
                var existingPatient = _db.PatientMasters.Find(model.CustomerId);
                if (existingPatient == null)
                {
                    return NotFound();
                }

                // Update the existing patient
                existingPatient.Name = model.Name;
                existingPatient.Phone = model.Phone;
                existingPatient.Email = model.Email;
                existingPatient.GSTNo = model.GSTNo;
                existingPatient.Address = model.Address;
                existingPatient.State = model.State;
                existingPatient.City = model.City;
                existingPatient.Pin = model.Pin;
                existingPatient.postoffice = model.postoffice;
                existingPatient.village = model.village;
                existingPatient.Rating = model.Rating;
                existingPatient.Status = model.Status;
                existingPatient.AadhaarNo = model.AadhaarNo;
                existingPatient.PanNo = model.PanNo;

                _db.PatientMasters.Update(existingPatient);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            // If model state is invalid, return to edit view with data
            var states = _db.AllStates.ToList();
            ViewBag.States = states;
            return View(model);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var patient = _db.PatientMasters.Find(id);

            if (patient != null)
            {
                _db.PatientMasters.Remove(patient);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult GetCities(string stateCode)
        {
            Console.WriteLine($"GetCities called with stateCode: {stateCode}");
            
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

                Console.WriteLine($"Found {cities.Count} cities for state {stateCode}");
                
                return Json(cities.Select(c => new {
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
                        .Select(x => new {
                            pincode = x.pincode.ToString(),
                            officename = x.officename ?? ""
                        })
                        .ToList();

                    Console.WriteLine($"Found {pincodes.Count} pincodes for search: {searchTerm}");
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
                        var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var data = System.Text.Json.JsonSerializer.Deserialize<List<PincodeResponse>>(content, options);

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

                                return Json(new {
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