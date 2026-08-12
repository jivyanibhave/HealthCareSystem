using HealthcareMVC.DTOs.Doctor;
using HealthcareMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

namespace HealthcareMVC.Controllers
{
    public class DoctorController : Controller
    {
        private readonly HttpClient _httpClient;

        public DoctorController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7295/api/"); // Change to your API URL
        }

        // GET: Doctor
        // GET: Doctor/Details/5

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("Doctor");

            if (!response.IsSuccessStatusCode)
                return View(new List<DoctorResponseDto>());

            var json = await response.Content.ReadAsStringAsync();
            var doctors = JsonConvert.DeserializeObject<List<DoctorResponseDto>>(json);

            return View(doctors);
        }
        public async Task<IActionResult> Details(int id)
        {
            var response = await _httpClient.GetAsync($"Doctor/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var doctor = JsonConvert.DeserializeObject<DoctorResponseDto>(json);

            return View(doctor);
        }

        // GET: Doctor/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Doctor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DoctorResponseDto doctor)
        {
            if (!ModelState.IsValid)
                return View(doctor);

            var json = System.Text.Json.JsonSerializer.Serialize(doctor);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Doctor", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(doctor);
        }

        // GET: Doctor/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"Doctor/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var doctor = JsonConvert.DeserializeObject<DoctorResponseDto>(json);

            return View(doctor);
        }

        // POST: Doctor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DoctorVM doctor)
        {
            if (id != doctor.Id)
                return BadRequest();

            var json = System.Text.Json.JsonSerializer.Serialize(doctor);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"Doctor/{id}", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(doctor);
        }

        // GET: Doctor/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"Doctor/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var doctor = JsonConvert.DeserializeObject<DoctorResponseDto>(json);

            return View(doctor);
        }

        // POST: Doctor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"Doctor/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}