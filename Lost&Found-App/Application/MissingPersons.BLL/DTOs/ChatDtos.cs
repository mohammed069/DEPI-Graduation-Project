using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.DTOs
{
    public class SendMessageDtos
    {
        public int ConversationId { get; set; }
        public int SenderId { get; set; }
        public string Content { get; set; } = null!;
    }

    public class MessageDtos
    {
        public int Id { get; set; }
        public int? ConversationId { get; set; }
        public int? SenderId { get; set; }
        public string? Content { get; set; }
        public DateTime? SentAt { get; set; }
        public bool IsRead { get; set; }
    }

    public class ConversationDtos
    {
        public int Id { get; set; }
        public int? MatchId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int UnreadCount { get; set; }
        public MessageDtos? LastMessage { get; set; }
    }
}
