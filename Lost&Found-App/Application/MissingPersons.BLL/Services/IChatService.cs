using System;
using System.Collections.Generic;
using System.Text;
using MissingPersons.BLL.DTOs;
namespace MissingPersons.BLL.Services
{
    public interface IChatService
    {
        Task<Result<int>> GetOrCreateConversationAsync(int matchId);
        Task<Result<List<ConversationDtos>>> GetMyConversationsAsync(int userId);
        Task<Result<int>> SendMessageAsync(SendMessageDtos dto);
        Task<Result<List<MessageDtos>>> GetMessagesAsync(int conversationId, int userId);
        Task<Result<int>> GetUnreadCountAsync(int userId);
        Task<Result> DeleteMessageAsync(int messageId, int userId);
    }

}
