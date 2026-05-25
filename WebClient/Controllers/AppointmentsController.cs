using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebClient.Models;

namespace WebClient.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AppointmentsController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int doctorId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var doctor = await client.GetFromJsonAsync<DoctorViewModel>(
                $"{gatewayUrl}/api/doctors/{doctorId}"
            );

            if (doctor == null)
            {
                return NotFound("Không tìm thấy bác sĩ.");
            }

            var model = new AppointmentCreateViewModel
            {
                DoctorId = doctor.Id,
                DoctorName = doctor.FullName,
                AppointmentDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                AppointmentTime = new TimeOnly(8, 0)
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AppointmentCreateViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var request = new AppointmentRequest
            {
                PatientId = userId.Value,
                DoctorId = model.DoctorId,
                AppointmentDate = model.AppointmentDate,
                AppointmentTime = model.AppointmentTime,
                Reason = model.Reason
            };

            var response = await client.PostAsJsonAsync(
                $"{gatewayUrl}/api/appointments",
                request
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Đặt lịch khám thành công.";

            return RedirectToAction("MyAppointments");
        }

        public async Task<IActionResult> MyAppointments()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var appointments = await client.GetFromJsonAsync<List<AppointmentViewModel>>(
                $"{gatewayUrl}/api/appointments/patient/{userId.Value}"
            ) ?? new List<AppointmentViewModel>();

            await LoadDoctorNamesAsync(appointments);

            return View(appointments);
        }

        public async Task<IActionResult> Cancel(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.PutAsync(
                $"{gatewayUrl}/api/appointments/{id}/cancel",
                null
            );

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Không thể hủy lịch hẹn.";
            }
            else
            {
                TempData["SuccessMessage"] = "Hủy lịch hẹn thành công.";
            }

            return RedirectToAction("MyAppointments");
        }
        private async Task LoadDoctorNamesAsync(List<AppointmentViewModel> appointments)
        {
            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            foreach (var appointment in appointments)
            {
                try
                {
                    var doctor = await client.GetFromJsonAsync<DoctorViewModel>(
                        $"{gatewayUrl}/api/doctors/{appointment.DoctorId}"
                    );

                    appointment.DoctorName = doctor?.FullName ?? $"Bác sĩ #{appointment.DoctorId}";
                }
                catch
                {
                    appointment.DoctorName = $"Bác sĩ #{appointment.DoctorId}";
                }
            }
        }
    }
}