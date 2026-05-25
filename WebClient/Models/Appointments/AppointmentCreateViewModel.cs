using System.ComponentModel.DataAnnotations;

namespace WebClient.Models
{
    public class AppointmentCreateViewModel
    {
        public int DoctorId { get; set; }

        public string DoctorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày khám.")]
        public DateOnly AppointmentDate { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn giờ khám.")]
        public TimeOnly AppointmentTime { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lý do khám.")]
        public string Reason { get; set; } = string.Empty;
    }
}