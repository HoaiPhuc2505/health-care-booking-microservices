using ChatService.Data;
using ChatService.DTOs;
using ChatService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatMessagesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChatMessagesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChatMessageResponse>>> GetMessages()
        {
            var messages = await _context.ChatMessages
                .OrderByDescending(m => m.CreatedAt)
                .Select(m => new ChatMessageResponse
                {
                    Id = m.Id,
                    UserId = m.UserId,
                    SenderRole = m.SenderRole,
                    Message = m.Message,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt
                })
                .ToListAsync();

            return Ok(messages);
        }

        [HttpGet("conversation/{userId}")]
        public async Task<ActionResult<IEnumerable<ChatMessageResponse>>> GetConversation(int userId)
        {
            var messages = await _context.ChatMessages
                .Where(m => m.UserId == userId)
                .OrderBy(m => m.CreatedAt)
                .Select(m => new ChatMessageResponse
                {
                    Id = m.Id,
                    UserId = m.UserId,
                    SenderRole = m.SenderRole,
                    Message = m.Message,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt
                })
                .ToListAsync();

            return Ok(messages);
        }

        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<int>>> GetChatUsers()
        {
            var userIds = await _context.ChatMessages
                .Select(m => m.UserId)
                .Distinct()
                .OrderBy(id => id)
                .ToListAsync();

            return Ok(userIds);
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            var count = await _context.ChatMessages
                .CountAsync(m => m.SenderRole == "Patient" && !m.IsRead);

            return Ok(count);
        }

        [HttpGet("unread-count/{userId}")]
        public async Task<ActionResult<int>> GetUnreadCountByUser(int userId)
        {
            var count = await _context.ChatMessages
                .CountAsync(m =>
                    m.UserId == userId &&
                    m.SenderRole == "Admin" &&
                    !m.IsRead);

            return Ok(count);
        }

        [HttpPost]
        public async Task<ActionResult<ChatMessageResponse>> SendMessage(ChatMessageRequest request)
        {
            if (request.UserId <= 0)
            {
                return BadRequest("UserId không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Nội dung tin nhắn không được để trống.");
            }

            var validRoles = new List<string> { "Patient", "Admin" };

            if (!validRoles.Contains(request.SenderRole))
            {
                return BadRequest("SenderRole không hợp lệ.");
            }

            var message = new ChatMessage
            {
                UserId = request.UserId,
                SenderRole = request.SenderRole,
                Message = request.Message,
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(MapToResponse(message));
        }

        [HttpPut("conversation/{userId}/read-by-admin")]
        public async Task<IActionResult> MarkConversationReadByAdmin(int userId)
        {
            var messages = await _context.ChatMessages
                .Where(m =>
                    m.UserId == userId &&
                    m.SenderRole == "Patient" &&
                    !m.IsRead)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = true;
            }

            await _context.SaveChangesAsync();

            return Ok("Đã đánh dấu các tin nhắn của bệnh nhân là đã đọc.");
        }

        [HttpPut("conversation/{userId}/read-by-patient")]
        public async Task<IActionResult> MarkConversationReadByPatient(int userId)
        {
            var messages = await _context.ChatMessages
                .Where(m =>
                    m.UserId == userId &&
                    m.SenderRole == "Admin" &&
                    !m.IsRead)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = true;
            }

            await _context.SaveChangesAsync();

            return Ok("Đã đánh dấu các tin nhắn của admin là đã đọc.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var message = await _context.ChatMessages.FindAsync(id);

            if (message == null)
            {
                return NotFound("Không tìm thấy tin nhắn.");
            }

            _context.ChatMessages.Remove(message);
            await _context.SaveChangesAsync();

            return Ok("Xóa tin nhắn thành công.");
        }

        private static ChatMessageResponse MapToResponse(ChatMessage message)
        {
            return new ChatMessageResponse
            {
                Id = message.Id,
                UserId = message.UserId,
                SenderRole = message.SenderRole,
                Message = message.Message,
                IsRead = message.IsRead,
                CreatedAt = message.CreatedAt
            };
        }
    }
}