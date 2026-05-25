namespace WebClient.Models
{
    public class ChatMessageRequest
    {
        public int UserId { get; set; }

        public string SenderRole { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}