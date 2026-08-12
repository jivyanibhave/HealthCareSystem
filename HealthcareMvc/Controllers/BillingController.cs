using HealthcareMVC.DTOs.Billing;
using HealthcareMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;

namespace HealthcareMVC.Controllers
{
    public class BillingController : Controller
    {
        private readonly HttpClient _httpClient;

        public BillingController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7295/api/"); // Change to your API URL
        }

        // GET: Billing
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("Billing");

            if (!response.IsSuccessStatusCode)
                return View(new List<BillingVM>());

            var json = await response.Content.ReadAsStringAsync();
            var billings = JsonConvert.DeserializeObject<List<BillingResponseVMDto>>(json);

            return View(billings);
        }

        // GET: Billing/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var response = await _httpClient.GetAsync($"Billing/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var billing = JsonConvert.DeserializeObject<BillingVM>(json);

            return View(billing);
        }

        // GET: Billing/Create
        public IActionResult Create()
        {
            return View();
        }


        // POST: Billing/Create
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBillingVMDto billing)
        {
            if (!ModelState.IsValid)
                return View(billing);

            var json = System.Text.Json.JsonSerializer.Serialize(billing);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Billing", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(billing);
        }

        // GET: Billing/Edit/5
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var response = await _httpClient.GetAsync($"Billing/{id}");

        //    if (!response.IsSuccessStatusCode)
        //        return NotFound();

        //    var json = await response.Content.ReadAsStringAsync();
        //    var billing = JsonConvert.DeserializeObject<BillingResponseVMDto>(json);

        //    return View(billing);
        //}

        // GET: Billing/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"Billing/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();

            var billing = JsonConvert.DeserializeObject<BillingResponseVMDto>(json);

            if (billing == null)
                return NotFound();

            var updateDto = new UpdateBillingVMDto
            {
                BillId = billing.BillId,
                PatientId = billing.PatientId,
                AppointmentId = billing.AppointmentId,
                ConsultationFee = billing.ConsultationFee,
                MedicineFee = billing.MedicineFee,
                LabFee = billing.LabFee,
                Discount = billing.Discount,
                GST = billing.GST,
                TotalAmount = billing.TotalAmount,
                PaymentStatus = billing.PaymentStatus
            };

            return View(updateDto);
        }

        // POST: Billing/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateBillingVMDto billing)
        {
            if (id != billing.BillId)
                return BadRequest();

            var json = System.Text.Json.JsonSerializer.Serialize(billing);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"Billing/{id}", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(billing);
        }

        // GET: Billing/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"Billing/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var billing = JsonConvert.DeserializeObject<BillingVM>(json);

            return View(billing);
        }

        // POST: Billing/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"Billing/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}