using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebClient.Models;

namespace WebClient.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public PaymentsController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Create(int appointmentId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new PaymentCreateViewModel
            {
                AppointmentId = appointmentId,
                UserId = userId.Value,
                Amount = 150000,
                PaymentMethod = "FakePayment"
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PaymentCreateViewModel model)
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

            if (model.PaymentMethod == "VNPay")
            {
                var vnPayRequest = new
                {
                    AppointmentId = model.AppointmentId,
                    UserId = userId.Value,
                    Amount = model.Amount
                };

                var vnPayResponse = await client.PostAsJsonAsync(
                    $"{gatewayUrl}/api/payments/vnpay-create",
                    vnPayRequest
                );

                if (!vnPayResponse.IsSuccessStatusCode)
                {
                    var errorMessage = await vnPayResponse.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", errorMessage);
                    return View(model);
                }

                var vnPayPayment = await vnPayResponse.Content.ReadFromJsonAsync<VnPayPaymentResponse>();

                if (vnPayPayment == null || string.IsNullOrWhiteSpace(vnPayPayment.PaymentUrl))
                {
                    ModelState.AddModelError("", "Không thể tạo URL thanh toán VNPay.");
                    return View(model);
                }

                return Redirect(vnPayPayment.PaymentUrl);
            }

            var request = new PaymentRequest
            {
                AppointmentId = model.AppointmentId,
                UserId = userId.Value,
                Amount = model.Amount,
                PaymentMethod = model.PaymentMethod
            };

            var createResponse = await client.PostAsJsonAsync(
                $"{gatewayUrl}/api/payments",
                request
            );

            if (!createResponse.IsSuccessStatusCode)
            {
                var errorMessage = await createResponse.Content.ReadAsStringAsync();
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            var payment = await createResponse.Content.ReadFromJsonAsync<PaymentViewModel>();

            if (payment == null)
            {
                ModelState.AddModelError("", "Không thể tạo giao dịch thanh toán.");
                return View(model);
            }

            var successResponse = await client.PutAsync(
                $"{gatewayUrl}/api/payments/{payment.Id}/success",
                null
            );

            if (!successResponse.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Tạo giao dịch thành công nhưng thanh toán thất bại.";
                return RedirectToAction("MyAppointments", "Appointments");
            }

            TempData["SuccessMessage"] = "Thanh toán thành công.";

            return RedirectToAction("MyPayments");
        }

        public async Task<IActionResult> MyPayments()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var gatewayUrl = _configuration["ApiSettings:GatewayUrl"];
            var client = _httpClientFactory.CreateClient();

            var payments = await client.GetFromJsonAsync<List<PaymentViewModel>>(
                $"{gatewayUrl}/api/payments/user/{userId.Value}"
            );

            return View(payments ?? new List<PaymentViewModel>());
        }
        public IActionResult VnPayResult(int paymentId, string status, string transactionCode)
        {
            ViewBag.PaymentId = paymentId;
            ViewBag.Status = status;
            ViewBag.TransactionCode = transactionCode;

            if (status == "Success")
            {
                TempData["SuccessMessage"] = "Thanh toán VNPay thành công.";
            }
            else
            {
                TempData["ErrorMessage"] = "Thanh toán VNPay thất bại hoặc bị hủy.";
            }

            return View();
        }
    }
}