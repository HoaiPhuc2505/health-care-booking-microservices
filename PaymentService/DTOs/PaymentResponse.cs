namespace PaymentService.DTOs
{
    public class PaymentResponse
    {
        public int Id { get; set; }

        public int AppointmentId { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string TransactionCode { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? PaidAt { get; set; }
    }
}