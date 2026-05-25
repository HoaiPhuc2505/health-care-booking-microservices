using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebClient.Models;

namespace WebClient.Controllers
{
    public class ChatController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ChatController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        private string GatewayUrl => _configuration["ApiSettings:GatewayUrl"] ?? "";

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var fullName = HttpContext.Session.GetString("FullName");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var client = _httpClientFactory.CreateClient();

            await client.PutAsync(
                $"{GatewayUrl}/api/chatmessages/conversation/{userId.Value}/read-by-patient",
                null
            );

            var messages = await client.GetFromJsonAsync<List<ChatMessageViewModel>>(
                $"{GatewayUrl}/api/chatmessages/conversation/{userId.Value}"
            ) ?? new List<ChatMessageViewModel>();

            var model = new ChatPageViewModel
            {
                UserId = userId.Value,
                UserFullName = fullName ?? "",
                Messages = messages
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Send(ChatPageViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(model.NewMessage))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập nội dung tin nhắn.";
                return RedirectToAction("Index");
            }

            var client = _httpClientFactory.CreateClient();

            var request = new ChatMessageRequest
            {
                UserId = userId.Value,
                SenderRole = "Patient",
                Message = model.NewMessage
            };

            var response = await client.PostAsJsonAsync(
                $"{GatewayUrl}/api/chatmessages",
                request
            );

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Không thể gửi tin nhắn.";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Admin()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var client = _httpClientFactory.CreateClient();

            var userIds = await client.GetFromJsonAsync<List<int>>(
                $"{GatewayUrl}/api/chatmessages/users"
            ) ?? new List<int>();

            var users = new List<AdminChatUserViewModel>();

            foreach (var userId in userIds)
            {
                try
                {
                    var user = await client.GetFromJsonAsync<UserViewModel>(
                        $"{GatewayUrl}/api/users/{userId}"
                    );

                    users.Add(new AdminChatUserViewModel
                    {
                        UserId = userId,
                        FullName = user?.FullName ?? $"User #{userId}",
                        Email = user?.Email ?? ""
                    });
                }
                catch
                {
                    users.Add(new AdminChatUserViewModel
                    {
                        UserId = userId,
                        FullName = $"User #{userId}",
                        Email = ""
                    });
                }
            }

            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Conversation(int userId)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var client = _httpClientFactory.CreateClient();

            await client.PutAsync(
                $"{GatewayUrl}/api/chatmessages/conversation/{userId}/read-by-admin",
                null
            );

            var messages = await client.GetFromJsonAsync<List<ChatMessageViewModel>>(
                $"{GatewayUrl}/api/chatmessages/conversation/{userId}"
            ) ?? new List<ChatMessageViewModel>();

            string fullName = $"User #{userId}";

            try
            {
                var user = await client.GetFromJsonAsync<UserViewModel>(
                    $"{GatewayUrl}/api/users/{userId}"
                );

                if (user != null)
                {
                    fullName = user.FullName;
                }
            }
            catch
            {
            }

            var model = new ChatPageViewModel
            {
                UserId = userId,
                UserFullName = fullName,
                Messages = messages
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AdminSend(ChatPageViewModel model)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(model.NewMessage))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập nội dung phản hồi.";
                return RedirectToAction("Conversation", new { userId = model.UserId });
            }

            var client = _httpClientFactory.CreateClient();

            var request = new ChatMessageRequest
            {
                UserId = model.UserId,
                SenderRole = "Admin",
                Message = model.NewMessage
            };

            var response = await client.PostAsJsonAsync(
                $"{GatewayUrl}/api/chatmessages",
                request
            );

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Không thể gửi phản hồi.";
            }

            return RedirectToAction("Conversation", new { userId = model.UserId });
        }
    }
}