using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebClient.Models;

namespace WebClient.Controllers
{
    public class AdminSpecialtiesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AdminSpecialtiesController(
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

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var specialties = await client.GetFromJsonAsync<List<SpecialtyViewModel>>(
                $"{gatewayUrl}/api/specialties"
            );

            return View(specialties ?? new List<SpecialtyViewModel>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SpecialtyRequestViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.PostAsJsonAsync(
                $"{gatewayUrl}/api/specialties",
                model
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Thêm chuyên khoa thành công.";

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

            var specialty = await client.GetFromJsonAsync<SpecialtyRequestViewModel>(
                $"{gatewayUrl}/api/specialties/{id}"
            );

            if (specialty == null)
            {
                return NotFound("Không tìm thấy chuyên khoa.");
            }

            return View(specialty);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, SpecialtyRequestViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.PutAsJsonAsync(
                $"{gatewayUrl}/api/specialties/{id}",
                model
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Cập nhật chuyên khoa thành công.";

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
                $"{gatewayUrl}/api/specialties/{id}"
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Xóa chuyên khoa thành công.";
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