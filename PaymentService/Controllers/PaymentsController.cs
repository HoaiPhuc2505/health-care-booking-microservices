using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.DTOs;
using PaymentService.Models;
using PaymentService.Helpers;
using System.Globalization;

namespace PaymentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public PaymentsController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentResponse>>> GetPayments()
        {
            var payments = await _context.Payments
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PaymentResponse
                {
                    Id = p.Id,
                    AppointmentId = p.AppointmentId,
                    UserId = p.UserId,
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    Status = p.Status,
                    TransactionCode = p.TransactionCode,
                    CreatedAt = p.CreatedAt,
                    PaidAt = p.PaidAt
                })
                .ToListAsync();

            return Ok(payments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentResponse>> GetPaymentById(int id)
        {
            var payment = await _context.Payments
                .Where(p => p.Id == id)
                .Select(p => new PaymentResponse
                {
                    Id = p.Id,
                    AppointmentId = p.AppointmentId,
                    UserId = p.UserId,
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    Status = p.Status,
                    TransactionCode = p.TransactionCode,
                    CreatedAt = p.CreatedAt,
                    PaidAt = p.PaidAt
                })
                .FirstOrDefaultAsync();

            if (payment == null)
            {
                return NotFound("Không tìm thấy giao dịch thanh toán.");
            }

            return Ok(payment);
        }

        [HttpGet("appointment/{appointmentId}")]
        public async Task<ActionResult<IEnumerable<PaymentResponse>>> GetPaymentsByAppointment(int appointmentId)
        {
            var payments = await _context.Payments
                .Where(p => p.AppointmentId == appointmentId)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PaymentResponse
                {
                    Id = p.Id,
                    AppointmentId = p.AppointmentId,
                    UserId = p.UserId,
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    Status = p.Status,
                    TransactionCode = p.TransactionCode,
                    CreatedAt = p.CreatedAt,
                    PaidAt = p.PaidAt
                })
                .ToListAsync();

            return Ok(payments);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<PaymentResponse>>> GetPaymentsByUser(int userId)
        {
            var payments = await _context.Payments
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PaymentResponse
                {
                    Id = p.Id,
                    AppointmentId = p.AppointmentId,
                    UserId = p.UserId,
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    Status = p.Status,
                    TransactionCode = p.TransactionCode,
                    CreatedAt = p.CreatedAt,
                    PaidAt = p.PaidAt
                })
                .ToListAsync();

            return Ok(payments);
        }

        [HttpPost]
        public async Task<ActionResult<PaymentResponse>> CreatePayment(PaymentRequest request)
        {
            if (request.Amount <= 0)
            {
                return BadRequest("Số tiền thanh toán phải lớn hơn 0.");
            }

            if (string.IsNullOrWhiteSpace(request.PaymentMethod))
            {
                return BadRequest("Vui lòng chọn phương thức thanh toán.");
            }

            var existingSuccessPayment = await _context.Payments
                .AnyAsync(p =>
                    p.AppointmentId == request.AppointmentId &&
                    p.Status == "Success");

            if (existingSuccessPayment)
            {
                return BadRequest("Lịch hẹn này đã được thanh toán.");
            }

            var payment = new Payment
            {
                AppointmentId = request.AppointmentId,
                UserId = request.UserId,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod,
                Status = "Pending",
                TransactionCode = GenerateTransactionCode(),
                CreatedAt = DateTime.Now
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            var response = MapToResponse(payment);

            return Ok(response);
        }

        [HttpPost("vnpay-create")]
        public async Task<ActionResult<VnPayPaymentResponse>> CreateVnPayPayment(VnPayPaymentRequest request)
        {
            if (request.Amount <= 0)
            {
                return BadRequest("Số tiền thanh toán phải lớn hơn 0.");
            }

            var existingSuccessPayment = await _context.Payments
                .AnyAsync(p =>
                    p.AppointmentId == request.AppointmentId &&
                    p.Status == "Success");

            if (existingSuccessPayment)
            {
                return BadRequest("Lịch hẹn này đã được thanh toán.");
            }

            var payment = new Payment
            {
                AppointmentId = request.AppointmentId,
                UserId = request.UserId,
                Amount = request.Amount,
                PaymentMethod = "VNPay",
                Status = "Pending",
                TransactionCode = GenerateTransactionCode(),
                CreatedAt = DateTime.Now
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            var tmnCode = _configuration["VnPay:TmnCode"];
            var hashSecret = _configuration["VnPay:HashSecret"];
            var paymentUrl = _configuration["VnPay:PaymentUrl"];
            var returnUrl = _configuration["VnPay:ReturnUrl"];

            if (string.IsNullOrWhiteSpace(tmnCode) ||
                string.IsNullOrWhiteSpace(hashSecret) ||
                string.IsNullOrWhiteSpace(paymentUrl) ||
                string.IsNullOrWhiteSpace(returnUrl))
            {
                return BadRequest("Thiếu cấu hình VNPay trong appsettings.json.");
            }

            var amount = ((long)(request.Amount * 100)).ToString(CultureInfo.InvariantCulture);
            var createDate = DateTime.Now.ToString("yyyyMMddHHmmss");
            var expireDate = DateTime.Now.AddMinutes(15).ToString("yyyyMMddHHmmss");

            var vnpayParams = new SortedList<string, string>
    {
        { "vnp_Version", "2.1.0" },
        { "vnp_Command", "pay" },
        { "vnp_TmnCode", tmnCode },
        { "vnp_Amount", amount },
        { "vnp_CreateDate", createDate },
        { "vnp_CurrCode", "VND" },
        { "vnp_IpAddr", GetClientIpAddress() },
        { "vnp_Locale", "vn" },
        { "vnp_OrderInfo", VnPayHelper.CreateOrderInfo(payment.Id, payment.AppointmentId) },
        { "vnp_OrderType", "other" },
        { "vnp_ReturnUrl", returnUrl },
        { "vnp_TxnRef", VnPayHelper.CreateTxnRef(payment.Id) },
        { "vnp_ExpireDate", expireDate }
    };

            var redirectUrl = VnPayHelper.CreatePaymentUrl(
                paymentUrl,
                hashSecret,
                vnpayParams
            );

            var response = new VnPayPaymentResponse
            {
                PaymentId = payment.Id,
                PaymentUrl = redirectUrl,
                TransactionCode = payment.TransactionCode
            };

            return Ok(response);
        }

        [HttpGet("vnpay-return")]
        public async Task<IActionResult> VnPayReturn()
        {
            var hashSecret = _configuration["VnPay:HashSecret"];

            if (string.IsNullOrWhiteSpace(hashSecret))
            {
                return BadRequest("Thiếu cấu hình VNPay HashSecret.");
            }

            var vnpayData = Request.Query
                .ToDictionary(q => q.Key, q => q.Value.ToString());

            var isValidSignature = VnPayHelper.ValidateSignature(vnpayData, hashSecret);

            if (!isValidSignature)
            {
                return BadRequest("Chữ ký VNPay không hợp lệ.");
            }

            if (!vnpayData.TryGetValue("vnp_TxnRef", out var txnRef))
            {
                return BadRequest("Thiếu mã giao dịch VNPay.");
            }

            if (!int.TryParse(txnRef, out var paymentId))
            {
                return BadRequest("Mã giao dịch không hợp lệ.");
            }

            var payment = await _context.Payments.FindAsync(paymentId);

            if (payment == null)
            {
                return NotFound("Không tìm thấy giao dịch thanh toán.");
            }

            var responseCode = vnpayData.ContainsKey("vnp_ResponseCode")
                ? vnpayData["vnp_ResponseCode"]
                : "";

            var transactionStatus = vnpayData.ContainsKey("vnp_TransactionStatus")
                ? vnpayData["vnp_TransactionStatus"]
                : "";

            if (responseCode == "00" && transactionStatus == "00")
            {
                payment.Status = "Success";
                payment.PaidAt = DateTime.Now;
            }
            else
            {
                payment.Status = "Failed";
                payment.PaidAt = null;
            }

            await _context.SaveChangesAsync();

            var webClientReturnUrl = "https://localhost:7200/Payments/VnPayResult"
                + $"?paymentId={payment.Id}"
                + $"&status={payment.Status}"
                + $"&transactionCode={payment.TransactionCode}";

            return Redirect(webClientReturnUrl);
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<PaymentResponse>> UpdatePaymentStatus(
            int id,
            UpdatePaymentStatusRequest request)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound("Không tìm thấy giao dịch thanh toán.");
            }

            var validStatuses = new List<string>
            {
                "Pending",
                "Success",
                "Failed",
                "Cancelled"
            };

            if (!validStatuses.Contains(request.Status))
            {
                return BadRequest("Trạng thái thanh toán không hợp lệ.");
            }

            payment.Status = request.Status;

            if (request.Status == "Success")
            {
                payment.PaidAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return Ok(MapToResponse(payment));
        }

        [HttpPut("{id}/success")]
        public async Task<ActionResult<PaymentResponse>> MarkPaymentSuccess(int id)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound("Không tìm thấy giao dịch thanh toán.");
            }

            if (payment.Status == "Success")
            {
                return BadRequest("Giao dịch này đã thanh toán thành công trước đó.");
            }

            payment.Status = "Success";
            payment.PaidAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(MapToResponse(payment));
        }

        [HttpPut("{id}/failed")]
        public async Task<ActionResult<PaymentResponse>> MarkPaymentFailed(int id)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound("Không tìm thấy giao dịch thanh toán.");
            }

            if (payment.Status == "Success")
            {
                return BadRequest("Không thể chuyển giao dịch đã thành công sang thất bại.");
            }

            payment.Status = "Failed";
            payment.PaidAt = null;

            await _context.SaveChangesAsync();

            return Ok(MapToResponse(payment));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound("Không tìm thấy giao dịch thanh toán.");
            }

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            return Ok("Xóa giao dịch thanh toán thành công.");
        }

        private static string GenerateTransactionCode()
        {
            return $"PAY-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        }

        private static PaymentResponse MapToResponse(Payment payment)
        {
            return new PaymentResponse
            {
                Id = payment.Id,
                AppointmentId = payment.AppointmentId,
                UserId = payment.UserId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                Status = payment.Status,
                TransactionCode = payment.TransactionCode,
                CreatedAt = payment.CreatedAt,
                PaidAt = payment.PaidAt
            };
        }
        private string GetClientIpAddress()
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            if (string.IsNullOrWhiteSpace(ipAddress) || ipAddress == "::1")
            {
                return "127.0.0.1";
            }

            return ipAddress;
        }
    }
}