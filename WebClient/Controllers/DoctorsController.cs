using Microsoft.AspNetCore.Mvc;
using WebClient.Models;

namespace WebClient.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public DoctorsController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];

            var client = _httpClientFactory.CreateClient();

            var doctors = await client.GetFromJsonAsync<List<DoctorViewModel>>(
                $"{gatewayUrl}/api/doctors"
            );

            return View(doctors ?? new List<DoctorViewModel>());
        }

        public async Task<IActionResult> Specialties()
        {
            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];

            var client = _httpClientFactory.CreateClient();

            var specialties = await client.GetFromJsonAsync<List<SpecialtyViewModel>>(
                $"{gatewayUrl}/api/specialties"
            );

            return View(specialties ?? new List<SpecialtyViewModel>());
        }

        public async Task<IActionResult> BySpecialty(int id)
        {
            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];

            var client = _httpClientFactory.CreateClient();

            var doctors = await client.GetFromJsonAsync<List<DoctorViewModel>>(
                $"{gatewayUrl}/api/doctors/specialty/{id}"
            );

            return View("Index", doctors ?? new List<DoctorViewModel>());
        }
    }
}