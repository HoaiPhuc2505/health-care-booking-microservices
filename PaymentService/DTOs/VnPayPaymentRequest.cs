namespace PaymentService.DTOs
{
    public class VnPayPaymentRequest
    {
        public int AppointmentId { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }
    }
}