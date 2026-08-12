using HealthcareMVC.DTOs.Prescription;
using HealthcareMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

namespace HealthcareMVC.Controllers
{
    public class PrescriptionController : Controller
    {
        private readonly HttpClient _httpClient;

        public PrescriptionController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7295/api/"); // Change to your API URL
        }

        // GET: Prescription
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("Prescription");

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<PrescriptionResponseDto>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var prescriptions = JsonConvert.DeserializeObject<List<PrescriptionResponseDto>>(json);

            return View(prescriptions);
        }

        // GET: Prescription/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var response = await _httpClient.GetAsync($"Prescription/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var prescription = JsonConvert.DeserializeObject<PrescriptionResponseDto>(json);

            return View(prescription);
        }

        // GET: Prescription/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Prescription/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PrescriptionResponseDto prescription)
        {
            if (!ModelState.IsValid)
                return View(prescription);

            var json = System.Text.Json.JsonSerializer.Serialize(prescription);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Prescription", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(prescription);
        }

        // GET: Prescription/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"Prescription/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var prescription = JsonConvert.DeserializeObject<PrescriptionResponseDto>(json);

            return View(prescription);
        }

        // POST: Prescription/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PrescriptionResponseDto prescription)
        {
            if (id != prescription.PrescriptionId)
                return BadRequest();

            var json = System.Text.Json.JsonSerializer.Serialize(prescription);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"Prescription/{id}", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(prescription);
        }

        // GET: Prescription/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"Prescription/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var prescription = JsonConvert.DeserializeObject<PrescriptionResponseDto>(json);

            return View(prescription);
        }

        // POST: Prescription/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"Prescription/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}