using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebClient.Models;

namespace WebClient.Controllers
{
    public class AdminDoctorsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AdminDoctorsController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        private async Task<List<SpecialtyViewModel>> GetSpecialtiesAsync()
        {
            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            return await client.GetFromJsonAsync<List<SpecialtyViewModel>>(
                $"{gatewayUrl}/api/specialties"
            ) ?? new List<SpecialtyViewModel>();
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var doctors = await client.GetFromJsonAsync<List<DoctorViewModel>>(
                $"{gatewayUrl}/api/doctors"
            );

            return View(doctors ?? new List<DoctorViewModel>());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new DoctorRequestViewModel
            {
                Specialties = await GetSpecialtiesAsync(),
                IsActive = true
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DoctorRequestViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                model.Specialties = await GetSpecialtiesAsync();
                return View(model);
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.PostAsJsonAsync(
                $"{gatewayUrl}/api/doctors",
                model
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorMessage);
                model.Specialties = await GetSpecialtiesAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = "Thêm bác sĩ thành công.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var doctor = await client.GetFromJsonAsync<DoctorRequestViewModel>(
                $"{gatewayUrl}/api/doctors/{id}"
            );

            if (doctor == null)
            {
                return NotFound("Không tìm thấy bác sĩ.");
            }

            doctor.Specialties = await GetSpecialtiesAsync();

            return View(doctor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, DoctorRequestViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                model.Specialties = await GetSpecialtiesAsync();
                return View(model);
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.PutAsJsonAsync(
                $"{gatewayUrl}/api/doctors/{id}",
                model
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorMessage);
                model.Specialties = await GetSpecialtiesAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = "Cập nhật bác sĩ thành công.";

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.DeleteAsync(
                $"{gatewayUrl}/api/doctors/{id}"
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Xóa bác sĩ thành công.";
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = errorMessage;
            }

            return RedirectToAction("Index");
        }
    }
}