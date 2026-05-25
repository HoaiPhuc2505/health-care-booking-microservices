namespace PaymentService.DTOs
{
    public class VnPayPaymentResponse
    {
        public int PaymentId { get; set; }

        public string PaymentUrl { get; set; } = string.Empty;

        public string TransactionCode { get; set; } = string.Empty;
    }
}