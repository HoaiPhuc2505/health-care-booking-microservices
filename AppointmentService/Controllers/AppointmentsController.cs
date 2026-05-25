using AppointmentService.Data;
using AppointmentService.DTOs;
using AppointmentService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace AppointmentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AppointmentsController(
            AppDbContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        private async Task<bool> DoctorExistsAsync(int doctorId)
        {
            var doctorServiceUrl = _configuration["ServiceUrls:DoctorService"];

            if (string.IsNullOrWhiteSpace(doctorServiceUrl))
            {
                return false;
            }

            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync($"{doctorServiceUrl}/api/doctors/{doctorId}");

            return response.IsSuccessStatusCode;
        }

        private async Task<bool> PatientExistsAsync(int patientId)
        {
            var userServiceUrl = _configuration["ServiceUrls:UserService"];

            if (string.IsNullOrWhiteSpace(userServiceUrl))
            {
                return false;
            }

            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync($"{userServiceUrl}/api/users/{patientId}");

            return response.IsSuccessStatusCode;
        }

        private async Task CreateNotificationAsync(int userId, string title, string message)
        {
            var notificationServiceUrl = _configuration["ServiceUrls:NotificationService"];

            if (string.IsNullOrWhiteSpace(notificationServiceUrl))
            {
                return;
            }

            var client = _httpClientFactory.CreateClient();

            var notification = new NotificationRequest
            {
                UserId = userId,
                Title = title,
                Message = message
            };

            await client.PostAsJsonAsync($"{notificationServiceUrl}/api/notifications", notification);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentResponse>>> GetAppointments()
        {
            var appointments = await _context.Appointments
                .Select(a => new AppointmentResponse
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    AppointmentDate = a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    Reason = a.Reason,
                    Status = a.Status,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentResponse>> GetAppointmentById(int id)
        {
            var appointment = await _context.Appointments
                .Where(a => a.Id == id)
                .Select(a => new AppointmentResponse
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    AppointmentDate = a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    Reason = a.Reason,
                    Status = a.Status,
                    CreatedAt = a.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (appointment == null)
            {
                return NotFound("Không tìm thấy lịch hẹn.");
            }

            return Ok(appointment);
        }

        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<AppointmentResponse>>> GetAppointmentsByPatient(int patientId)
        {
            var appointments = await _context.Appointments
                .Where(a => a.PatientId == patientId)
                .Select(a => new AppointmentResponse
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    AppointmentDate = a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    Reason = a.Reason,
                    Status = a.Status,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<ActionResult<IEnumerable<AppointmentResponse>>> GetAppointmentsByDoctor(int doctorId)
        {
            var appointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .Select(a => new AppointmentResponse
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,
                    AppointmentDate = a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    Reason = a.Reason,
                    Status = a.Status,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpPost]
        public async Task<ActionResult<AppointmentResponse>> CreateAppointment(AppointmentRequest request)
        {
            var appointmentDateTime = request.AppointmentDate.ToDateTime(request.AppointmentTime);

            if (appointmentDateTime <= DateTime.Now)
            {
                return BadRequest("Không thể đặt lịch trong quá khứ.");
            }

            var validTimes = new List<TimeOnly>
            {
                new TimeOnly(8, 0),
                new TimeOnly(8, 30),
                new TimeOnly(9, 0),
                new TimeOnly(9, 30),
                new TimeOnly(10, 0),
                new TimeOnly(10, 30),
                new TimeOnly(11, 0),

                new TimeOnly(13, 0),
                new TimeOnly(13, 30),
                new TimeOnly(14, 0),
                new TimeOnly(14, 30),
                new TimeOnly(15, 0),
                new TimeOnly(15, 30),
                new TimeOnly(16, 0)
            };

            if (!validTimes.Contains(request.AppointmentTime))
            {
                return BadRequest("Giờ khám không hợp lệ. Vui lòng chọn giờ trong khung 08:00-11:00 hoặc 13:00-16:00, cách nhau 30 phút.");
            }
            var patientExists = await PatientExistsAsync(request.PatientId);

            if (!patientExists)
            {
                return BadRequest("Bệnh nhân không tồn tại.");
            }

            var doctorExists = await DoctorExistsAsync(request.DoctorId);

            if (!doctorExists)
            {
                return BadRequest("Bác sĩ không tồn tại.");
            }

            var isDoctorBusy = await _context.Appointments
                .AnyAsync(a =>
                    a.DoctorId == request.DoctorId &&
                    a.AppointmentDate == request.AppointmentDate &&
                    a.AppointmentTime == request.AppointmentTime &&
                    a.Status != "Cancelled");

            if (isDoctorBusy)
            {
                return BadRequest("Bác sĩ đã có lịch hẹn vào thời gian này.");
            }

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentDate = request.AppointmentDate,
                AppointmentTime = request.AppointmentTime,
                Reason = request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            await CreateNotificationAsync(
                appointment.PatientId,
                "Đặt lịch thành công",
                $"Lịch khám của bạn với bác sĩ có mã {appointment.DoctorId} vào ngày {appointment.AppointmentDate} lúc {appointment.AppointmentTime} đã được tạo và đang chờ xác nhận."
            );

            var response = new AppointmentResponse
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                AppointmentTime = appointment.AppointmentTime,
                Reason = appointment.Reason,
                Status = appointment.Status,
                CreatedAt = appointment.CreatedAt
            };

            return Ok(response);
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<AppointmentResponse>> UpdateAppointmentStatus(
            int id,
            UpdateAppointmentStatusRequest request)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound("Không tìm thấy lịch hẹn.");
            }

            var validStatuses = new List<string>
            {
                "Pending",
                "Confirmed",
                "Completed",
                "Cancelled"
            };

            if (!validStatuses.Contains(request.Status))
            {
                return BadRequest("Trạng thái lịch hẹn không hợp lệ.");
            }

            appointment.Status = request.Status;

            await _context.SaveChangesAsync();

            string notificationTitle = "Cập nhật lịch khám";
            string notificationMessage = request.Status switch
            {
                "Confirmed" => $"Lịch khám của bạn vào ngày {appointment.AppointmentDate} lúc {appointment.AppointmentTime} đã được xác nhận.",
                "Completed" => $"Lịch khám của bạn vào ngày {appointment.AppointmentDate} lúc {appointment.AppointmentTime} đã hoàn thành.",
                "Cancelled" => $"Lịch khám của bạn vào ngày {appointment.AppointmentDate} lúc {appointment.AppointmentTime} đã bị hủy.",
                _ => $"Lịch khám của bạn đã được cập nhật trạng thái thành {appointment.Status}."
            };

            await CreateNotificationAsync(
                appointment.PatientId,
                notificationTitle,
                notificationMessage
            );

            var response = new AppointmentResponse
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                AppointmentTime = appointment.AppointmentTime,
                Reason = appointment.Reason,
                Status = appointment.Status,
                CreatedAt = appointment.CreatedAt
            };

            return Ok(response);
        }

        [HttpPut("{id}/cancel")]
        public async Task<ActionResult<AppointmentResponse>> CancelAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound("Không tìm thấy lịch hẹn.");
            }

            if (appointment.Status == "Completed")
            {
                return BadRequest("Không thể hủy lịch hẹn đã hoàn thành.");
            }

            appointment.Status = "Cancelled";

            await _context.SaveChangesAsync();

            await CreateNotificationAsync(
                appointment.PatientId,
                "Hủy lịch khám",
                $"Lịch khám của bạn vào ngày {appointment.AppointmentDate} lúc {appointment.AppointmentTime} đã được hủy."
            );

            var response = new AppointmentResponse
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                AppointmentTime = appointment.AppointmentTime,
                Reason = appointment.Reason,
                Status = appointment.Status,
                CreatedAt = appointment.CreatedAt
            };

            return Ok(response);
        }
    }
}