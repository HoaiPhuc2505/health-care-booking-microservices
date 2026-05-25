using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebClient.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;

namespace WebClient.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AccountController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.PostAsJsonAsync(
                $"{gatewayUrl}/api/users/register",
                model
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Đăng ký thành công. Vui lòng đăng nhập.";

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var response = await client.PostAsJsonAsync(
                $"{gatewayUrl}/api/users/login",
                model
            );

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            var user = await response.Content.ReadFromJsonAsync<UserViewModel>();

            if (user == null)
            {
                ModelState.AddModelError("", "Không thể đọc thông tin người dùng.");
                return View(model);
            }

            var otpCode = new Random().Next(100000, 999999).ToString();

            HttpContext.Session.SetInt32("PendingUserId", user.Id);
            HttpContext.Session.SetString("PendingFullName", user.FullName);
            HttpContext.Session.SetString("PendingEmail", user.Email);
            HttpContext.Session.SetString("PendingRole", user.Role);
            HttpContext.Session.SetString("OtpCode", otpCode);

            TempData["DemoOtpCode"] = otpCode;

            return RedirectToAction("VerifyOtp");
        }

        [HttpGet]
        public IActionResult VerifyOtp()
        {
            var pendingUserId = HttpContext.Session.GetInt32("PendingUserId");

            if (pendingUserId == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        public IActionResult VerifyOtp(OtpViewModel model)
        {
            var pendingUserId = HttpContext.Session.GetInt32("PendingUserId");
            var pendingFullName = HttpContext.Session.GetString("PendingFullName");
            var pendingEmail = HttpContext.Session.GetString("PendingEmail");
            var pendingRole = HttpContext.Session.GetString("PendingRole");
            var otpCode = HttpContext.Session.GetString("OtpCode");

            if (pendingUserId == null || string.IsNullOrWhiteSpace(otpCode))
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                TempData["DemoOtpCode"] = otpCode;
                return View(model);
            }

            if (model.OtpCode != otpCode)
            {
                ModelState.AddModelError("", "Mã OTP không chính xác.");
                TempData["DemoOtpCode"] = otpCode;
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", pendingUserId.Value);
            HttpContext.Session.SetString("FullName", pendingFullName ?? "");
            HttpContext.Session.SetString("Email", pendingEmail ?? "");
            HttpContext.Session.SetString("Role", pendingRole ?? "");

            HttpContext.Session.Remove("PendingUserId");
            HttpContext.Session.Remove("PendingFullName");
            HttpContext.Session.Remove("PendingEmail");
            HttpContext.Session.Remove("PendingRole");
            HttpContext.Session.Remove("OtpCode");

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("GoogleResponse")
            };

            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> GoogleResponse()
        {
            var authenticateResult = await HttpContext.AuthenticateAsync();

            if (!authenticateResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Đăng nhập Google thất bại.";
                return RedirectToAction("Login");
            }

            var email = authenticateResult.Principal?.FindFirstValue(ClaimTypes.Email);
            var fullName = authenticateResult.Principal?.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["ErrorMessage"] = "Không lấy được email từ Google.";
                return RedirectToAction("Login");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            UserViewModel? user = null;

            var findUserResponse = await client.GetAsync(
                $"{gatewayUrl}/api/users/email/{Uri.EscapeDataString(email)}"
            );

            if (findUserResponse.IsSuccessStatusCode)
            {
                user = await findUserResponse.Content.ReadFromJsonAsync<UserViewModel>();
            }
            else
            {
                var registerModel = new RegisterViewModel
                {
                    FullName = fullName ?? email,
                    Email = email,
                    Password = Guid.NewGuid().ToString("N")[..12],
                    Phone = "Google Login"
                };

                var registerResponse = await client.PostAsJsonAsync(
                    $"{gatewayUrl}/api/users/register",
                    registerModel
                );

                if (!registerResponse.IsSuccessStatusCode)
                {
                    var error = await registerResponse.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Không thể tạo tài khoản Google: {error}";
                    return RedirectToAction("Login");
                }

                user = await registerResponse.Content.ReadFromJsonAsync<UserViewModel>();
            }

            if (user == null)
            {
                TempData["ErrorMessage"] = "Không thể đọc thông tin người dùng.";
                return RedirectToAction("Login");
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("Role", user.Role);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}