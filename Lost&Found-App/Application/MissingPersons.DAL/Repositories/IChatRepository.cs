using System;
using System.Collections.Generic;
using System.Text;
using MissingPersons.DAL.Models;
namespace MissingPersons.DAL.Repositories
{
    public interface IChatRepository
    {
        Task<Conversation?> GetConversationByIdAsync(int id);
        Task<Conversation?> GetConversationByMatchIdAsync(int matchId);
        Task<List<Conversation>> GetConversationsByUserIdAsync(int userId);
        Task AddConversationAsync(Conversation conversation);

        Task<Message?> GetMessageByIdAsync(int id);
        Task<List<Message>> GetMessagesAsync(int conversationId);
        Task<List<Message>> GetUnreadMessagesAsync(int conversationId, int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task AddMessageAsync(Message message);
        void RemoveMessage(Message message);
        Task<int> SaveChangesAsync();
    }

}
