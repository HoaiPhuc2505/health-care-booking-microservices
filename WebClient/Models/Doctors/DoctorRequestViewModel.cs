using System.ComponentModel.DataAnnotations;

namespace WebClient.Models
{
    public class DoctorRequestViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên bác sĩ.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn chuyên khoa.")]
        public int SpecialtyId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giới tính.")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập phòng khám.")]
        public string Room { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mô tả.")]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public List<SpecialtyViewModel> Specialties { get; set; } = new List<SpecialtyViewModel>();
    }
}