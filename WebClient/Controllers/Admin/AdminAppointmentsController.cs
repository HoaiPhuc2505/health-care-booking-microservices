using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebClient.Models;

namespace WebClient.Controllers
{
    public class AdminAppointmentsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AdminAppointmentsController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var appointments = await client.GetFromJsonAsync<List<AppointmentViewModel>>(
                $"{gatewayUrl}/api/appointments"
            ) ?? new List<AppointmentViewModel>();

            await LoadDoctorNamesAsync(appointments);
            await LoadPatientNamesAsync(appointments);

            return View(appointments);
        }

        public async Task<IActionResult> Confirm(int id)
        {
            return await UpdateStatus(id, "Confirmed");
        }

        public async Task<IActionResult> Complete(int id)
        {
            return await UpdateStatus(id, "Completed");
        }

        public async Task<IActionResult> Cancel(int id)
        {
            return await UpdateStatus(id, "Cancelled");
        }

        private async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var request = new UpdateAppointmentStatusRequest
            {
                Status = status
            };

            var response = await client.PutAsJsonAsync(
                $"{gatewayUrl}/api/appointments/{id}/status",
                request
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Cập nhật trạng thái lịch hẹn thành công.";
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = errorMessage;
            }

            return RedirectToAction("Index");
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
        private async Task LoadPatientNamesAsync(List<AppointmentViewModel> appointments)
        {
            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            foreach (var appointment in appointments)
            {
                try
                {
                    var patient = await client.GetFromJsonAsync<UserViewModel>(
                        $"{gatewayUrl}/api/users/{appointment.PatientId}"
                    );

                    appointment.PatientName = patient?.FullName ?? $"Bệnh nhân #{appointment.PatientId}";
                }
                catch
                {
                    appointment.PatientName = $"Bệnh nhân #{appointment.PatientId}";
                }
            }
        }
    }
}