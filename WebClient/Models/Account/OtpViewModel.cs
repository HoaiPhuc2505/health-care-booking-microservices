using System.ComponentModel.DataAnnotations;

namespace WebClient.Models
{
    public class OtpViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mã OTP.")]
        public string OtpCode { get; set; } = string.Empty;
    }
}