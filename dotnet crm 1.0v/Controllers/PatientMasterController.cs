using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using Dapper;
using System.Net.Http;
using System.Text.Json;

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

            ViewBag.States = new List<object>(); // No longer using database states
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

            ViewBag.States = new List<object>(); // No longer using database states
            ViewBag.Cities = new List<object>(); // No longer using database cities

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

            ViewBag.States = new List<object>();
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
        public async Task<IActionResult> GetAddressByPincode(string pincode)
        {
            if (string.IsNullOrEmpty(pincode) || pincode.Length != 6)
                return BadRequest(new { message = "Invalid Pincode" });

            try
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                };

                using (var client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromSeconds(20);
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                    
                    var url = $"https://api.postalpincode.in/pincode/{pincode}";
                    var response = await client.GetAsync(url);
                    
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        return Content(content, "application/json");
                    }
                    else
                    {
                        // Try fallback to HTTP if HTTPS failed with non-success
                        try {
                            using var clientHttp = new HttpClient();
                            var resHttp = await clientHttp.GetAsync($"http://api.postalpincode.in/pincode/{pincode}");
                            if (resHttp.IsSuccessStatusCode) {
                                return Content(await resHttp.Content.ReadAsStringAsync(), "application/json");
                            }
                        } catch {}
                    }
                }
            }
            catch (Exception ex)
            {
                // Final fallback - will try local DB below
            }

            // Local DB fallback if external API fails or throws
            try {
                if (double.TryParse(pincode, out double pDouble)) {
                    var localResults = _db.PinCodes.Where(x => x.Pincode == pDouble).ToList();
                    if (localResults.Any()) {
                        var first = localResults[0];
                        // Construct same structure as API
                        var apiFormat = new[] {
                            new {
                                Status = "Success",
                                PostOffice = localResults.Select(l => new {
                                    Name = l.OfficeName,
                                    State = "", // State and City info might be missing from this simple table
                                    District = ""
                                }).ToList()
                            }
                        };
                        return Json(apiFormat);
                    }
                }
            } catch {}

            return StatusCode(500, new { message = "Internal Server Error - External API down and local DB search failed" });
        }

        [HttpGet]
        public async Task<JsonResult> GetCities(string stateCode)
        {
            // Dummy method to avoid breaking existing AJAX calls, but returns empty as requested
            return Json(new List<object>());
        }

        [HttpGet]
        public async Task<JsonResult> SearchPincodes(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm)) return Json(new List<object>());

            try {
                // Search in local PinCodes table
                var results = _db.PinCodes
                    .Where(x => x.Pincode.ToString().Contains(searchTerm) || (x.OfficeName != null && x.OfficeName.Contains(searchTerm)))
                    .Take(10)
                    .Select(x => new {
                        pincode = x.Pincode.ToString(),
                        officename = x.OfficeName
                    })
                    .ToList();

                return Json(results);
            } catch (Exception ex) {
                return Json(new List<object>());
            }
        }
    }
}