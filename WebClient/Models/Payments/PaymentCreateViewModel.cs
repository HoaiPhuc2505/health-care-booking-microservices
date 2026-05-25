using System.ComponentModel.DataAnnotations;

namespace WebClient.Models
{
    public class PaymentCreateViewModel
    {
        public int AppointmentId { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; } = 150000; // tạo mặc định giá tiền để test, sau này sẽ lấy từ API trả về

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
        public string PaymentMethod { get; set; } = "FakePayment";
    }
}