namespace PaymentService.DTOs
{
    public class PaymentRequest
    {
        public int AppointmentId { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;
    }
}