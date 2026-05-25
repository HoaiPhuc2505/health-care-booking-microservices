using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebClient.Models;

namespace WebClient.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AdminDashboardController(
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
            ) ?? new List<SpecialtyViewModel>();

            var doctors = await client.GetFromJsonAsync<List<DoctorViewModel>>(
                $"{gatewayUrl}/api/doctors"
            ) ?? new List<DoctorViewModel>();

            var appointments = await client.GetFromJsonAsync<List<AppointmentViewModel>>(
                $"{gatewayUrl}/api/appointments"
            ) ?? new List<AppointmentViewModel>();

            var model = new AdminDashboardViewModel
            {
                TotalSpecialties = specialties.Count,
                TotalDoctors = doctors.Count,
                TotalAppointments = appointments.Count,
                PendingAppointments = appointments.Count(a => a.Status == "Pending"),
                ConfirmedAppointments = appointments.Count(a => a.Status == "Confirmed"),
                CompletedAppointments = appointments.Count(a => a.Status == "Completed"),
                CancelledAppointments = appointments.Count(a => a.Status == "Cancelled")
            };

            return View(model);
        }
    }
}