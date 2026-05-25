using System.ComponentModel.DataAnnotations;

namespace WebClient.Models
{
    public class SpecialtyRequestViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên chuyên khoa.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mô tả chuyên khoa.")]
        public string Description { get; set; } = string.Empty;
    }
}