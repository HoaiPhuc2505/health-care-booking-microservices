namespace NotificationService.DTOs
{
    public class NotificationRequest
    {
        public int UserId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}