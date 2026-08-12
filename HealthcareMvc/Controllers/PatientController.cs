using HealthcareMVC.DTOs.Patient;
using HealthcareMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

namespace HealthcareManagementMVC.Controllers
{
    public class PatientController : Controller
    {
        private readonly HttpClient _httpClient;

        public PatientController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7295/api/"); // Change to your API URL
        }

        // GET: Patient
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("Patient");

            if (!response.IsSuccessStatusCode)
                return View(new List<PatientResponseDto>());

            var json = await response.Content.ReadAsStringAsync();
            var patients = JsonConvert.DeserializeObject<List<PatientResponseDto>>(json);

            return View(patients);
        }

        // GET: Patient/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var response = await _httpClient.GetAsync($"Patient/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var patient = JsonConvert.DeserializeObject<PatientVM>(json);

            return View(patient);
        }

        // GET: Patient/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Patient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientVM patient)
        {
            if (!ModelState.IsValid)
                return View(patient);

            var json = System.Text.Json.JsonSerializer.Serialize(patient);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Patient", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Unable to save patient.");
            return View(patient);
        }

        // GET: Patient/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"Patient/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var patient = JsonConvert.DeserializeObject<PatientVM>(json);

            return View(patient);
        }

        // POST: Patient/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PatientVM patient)
        {
            if (id != patient.PatientId)
                return BadRequest();

            var json = System.Text.Json.JsonSerializer.Serialize(patient);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"Patient/{id}", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Unable to update patient.");
            return View(patient);
        }

        // GET: Patient/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"Patient/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var patient = JsonConvert.DeserializeObject<PatientVM>(json);

            return View(patient);
        }

        // POST: Patient/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"Patient/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return BadRequest();
        }

        // GET: Patient/Search
        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return RedirectToAction(nameof(Index));

            var response = await _httpClient.GetAsync($"Patient/search/{keyword}");

            if (!response.IsSuccessStatusCode)
                return View("Index", new List<PatientVM>());

            var json = await response.Content.ReadAsStringAsync();
            var patients = JsonConvert.DeserializeObject<List<PatientVM>>(json);

            return View("Index", patients);
        }
    }
}