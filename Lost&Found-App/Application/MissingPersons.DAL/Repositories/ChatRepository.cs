using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MissingPersons.DAL.Models;
namespace MissingPersons.DAL.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly LostFoundContext _context;

        public ChatRepository(LostFoundContext context)
        {
            _context = context;
        }

        public async Task<Conversation?> GetConversationByIdAsync(int id)
        {
            return await _context.Conversations
                .Include(c => c.Match!).ThenInclude(m => m.LostReport)
                .Include(c => c.Match!).ThenInclude(m => m.FoundReport)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Conversation?> GetConversationByMatchIdAsync(int matchId)
        {
            return await _context.Conversations
                .FirstOrDefaultAsync(c => c.MatchId == matchId);
        }

        public async Task<List<Conversation>> GetConversationsByUserIdAsync(int userId)
        {
            return await _context.Conversations
                .AsNoTracking()
                .Include(c => c.Messages)
                .Where(c => c.Match != null &&
                    ((c.Match.LostReport != null && c.Match.LostReport.UserId == userId) ||
                     (c.Match.FoundReport != null && c.Match.FoundReport.UserId == userId)))
                .OrderByDescending(c => c.Id)
                .ToListAsync();
        }

        public async Task AddConversationAsync(Conversation conversation)
        {
            await _context.Conversations.AddAsync(conversation);
        }
        public async Task<Message?> GetMessageByIdAsync(int id)
        {
            return await _context.Messages.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<Message>> GetMessagesAsync(int conversationId)
        {
            return await _context.Messages
                .AsNoTracking()
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<List<Message>> GetUnreadMessagesAsync(int conversationId, int userId)
        {
            // tracked, the service flips IsRead on these
            return await _context.Messages
                .Where(m => m.ConversationId == conversationId &&
                            m.SenderId != userId &&
                            m.IsRead != true)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _context.Messages
                .CountAsync(m => m.SenderId != userId &&
                                 m.IsRead != true &&
                                 m.Conversation != null &&
                                 m.Conversation.Match != null &&
                                 ((m.Conversation.Match.LostReport != null && m.Conversation.Match.LostReport.UserId == userId) ||
                                  (m.Conversation.Match.FoundReport != null && m.Conversation.Match.FoundReport.UserId == userId)));
        }

        public async Task AddMessageAsync(Message message)
        {
            await _context.Messages.AddAsync(message);
        }

        public void RemoveMessage(Message message)
        {
            _context.Messages.Remove(message);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
