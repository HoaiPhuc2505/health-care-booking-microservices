using System.ComponentModel.DataAnnotations;

namespace WebClient.Models
{
    public class ChatPageViewModel
    {
        public int UserId { get; set; }

        public string UserFullName { get; set; } = string.Empty;

        public List<ChatMessageViewModel> Messages { get; set; } = new List<ChatMessageViewModel>();

        [Required(ErrorMessage = "Vui lòng nhập nội dung tin nhắn.")]
        public string NewMessage { get; set; } = string.Empty;
    }
}