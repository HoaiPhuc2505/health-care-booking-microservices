using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebClient.Models;

namespace WebClient.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public NotificationsController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var notifications = await client.GetFromJsonAsync<List<NotificationViewModel>>(
                $"{gatewayUrl}/api/notifications/user/{userId.Value}"
            );

            return View(notifications ?? new List<NotificationViewModel>());
        }

        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.PutAsync(
                $"{gatewayUrl}/api/notifications/{id}/read",
                null
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Đã đánh dấu thông báo là đã đọc.";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể cập nhật thông báo.";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.DeleteAsync(
                $"{gatewayUrl}/api/notifications/{id}"
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Xóa thông báo thành công.";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa thông báo.";
            }

            return RedirectToAction("Index");
        }
    }
}