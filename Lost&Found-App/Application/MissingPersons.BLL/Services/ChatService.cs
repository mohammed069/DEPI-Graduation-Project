using FluentValidation;
using Microsoft.EntityFrameworkCore;
using MissingPersons.BLL.DTOs;
using MissingPersons.BLL.Models;
using MissingPersons.DAL.Models;
using MissingPersons.DAL.Repositories;

namespace MissingPersons.BLL.Services;

public class ChatService : IChatService {
    private readonly IChatRepository _repo;
    private readonly IMatchRepository _matchRepo;
    private readonly INotificationService _notifications;
    private readonly IValidator<SendMessageDtos> _sendValidator;

    public ChatService(
        IChatRepository repo,
        IMatchRepository matchRepo,
        INotificationService notifications,
        IValidator<SendMessageDtos> sendValidator) {
        _repo = repo;
        _matchRepo = matchRepo;
        _notifications = notifications;
        _sendValidator = sendValidator;
    }

    public async Task<Result<int>> GetOrCreateConversationAsync(int matchId, int userId) {
        var match = await _matchRepo.GetByIdWithDetailsAsync(matchId);
        if(match == null)
            return Result<int>.Failure(new Error("Chat.MatchNotFound", "Match not found."));

        var isParticipant = match.LostReport?.UserId == userId || match.FoundReport?.UserId == userId;
        if(!isParticipant)
            return Result<int>.Failure(new Error("Chat.Forbidden", "You are not part of this match."));

        if(match.Status != MatchConstants.Accepted)
            return Result<int>.Failure(
                new Error("Chat.MatchNotAccepted", "Chat is available only after the match is accepted."));

        var existing = await _repo.GetConversationByMatchIdAsync(matchId);
        if(existing != null)
            return Result<int>.Success(existing.Id);

        var conversation = new Conversation {
            MatchId = matchId,
            CreatedAt = DateTime.Now
        };

        try {
            await _repo.AddConversationAsync(conversation);
            await _repo.SaveChangesAsync();
            return Result<int>.Success(conversation.Id);
        } catch(DbUpdateException) {
            return Result<int>.Failure(
                new Error("Chat.CreateFailed", "Couldn't start the conversation."));
        }
    }

    public async Task<Result<List<ConversationDtos>>> GetMyConversationsAsync(int userId) {
        var list = await _repo.GetConversationsByUserIdAsync(userId);

        var dtos = list.Select(c => {
            var last = c.Messages.OrderByDescending(m => m.SentAt).FirstOrDefault();
            return new ConversationDtos {
                Id = c.Id,
                MatchId = c.MatchId,
                CreatedAt = c.CreatedAt,
                UnreadCount = c.Messages.Count(m => m.SenderId != userId && m.IsRead != true),
                LastMessage = last == null ? null : MapToDto(last)
            };
        }).ToList();

        return Result<List<ConversationDtos>>.Success(dtos);
    }

    public async Task<Result<int>> SendMessageAsync(SendMessageDtos dto) {
        var validation = await _sendValidator.ValidateAsync(dto);
        if(!validation.IsValid)
            return Result<int>.Failure(ToError(validation));

        var conversation = await _repo.GetConversationByIdAsync(dto.ConversationId);
        if(conversation == null)
            return Result<int>.Failure(new Error("Chat.NotFound", "Conversation not found."));

        if(!IsParticipant(conversation, dto.SenderId))
            return Result<int>.Failure(new Error("Chat.Forbidden", "You are not part of this conversation."));

        var message = new Message {
            ConversationId = dto.ConversationId,
            SenderId = dto.SenderId,
            Content = dto.Content.Trim(),
            SentAt = DateTime.Now,
            IsRead = false
        };

        try {
            await _repo.AddMessageAsync(message);
            await _repo.SaveChangesAsync();
        } catch(DbUpdateException) {
            return Result<int>.Failure(new Error("Chat.SendFailed", "Couldn't send the message."));
        }

        var otherUserId = GetOtherUserId(conversation, dto.SenderId);
        if(otherUserId.HasValue) {
            await _notifications.CreateAsync(new CreateNotificationDtos {
                UserId = otherUserId.Value,
                Type = NotificationConstants.NewMessage,
                Message = "You have a new message.",
                ReferenceType = NotificationConstants.ConversationRef,
                ReferenceId = conversation.Id
            });
        }

        return Result<int>.Success(message.Id);
    }

    public async Task<Result<List<MessageDtos>>> GetMessagesAsync(int conversationId, int userId) {
        var conversation = await _repo.GetConversationByIdAsync(conversationId);
        if(conversation == null)
            return Result<List<MessageDtos>>.Failure(new Error("Chat.NotFound", "Conversation not found."));

        if(!IsParticipant(conversation, userId))
            return Result<List<MessageDtos>>.Failure(new Error("Chat.Forbidden", "You are not part of this conversation."));

        var unread = await _repo.GetUnreadMessagesAsync(conversationId, userId);
        if(unread.Count > 0) {
            foreach(var m in unread)
                m.IsRead = true;
            await _repo.SaveChangesAsync();
        }

        var messages = await _repo.GetMessagesAsync(conversationId);
        return Result<List<MessageDtos>>.Success(messages.Select(MapToDto).ToList());
    }

    public async Task<Result<int>> GetUnreadCountAsync(int userId) {
        return Result<int>.Success(await _repo.GetUnreadCountAsync(userId));
    }

    public async Task<Result> DeleteMessageAsync(int messageId, int userId) {
        var message = await _repo.GetMessageByIdAsync(messageId);
        if(message == null)
            return Result.Failure(new Error("Chat.MessageNotFound", "Message not found."));

        if(message.SenderId != userId)
            return Result.Failure(new Error("Chat.Forbidden", "You can only delete your own messages."));

        try {
            _repo.RemoveMessage(message);
            await _repo.SaveChangesAsync();
            return Result.Success();
        } catch(DbUpdateException) {
            return Result.Failure(new Error("Chat.DeleteFailed", "Couldn't delete the message."));
        }
    }

    private static bool IsParticipant(Conversation c, int userId) =>
        c.Match?.LostReport?.UserId == userId || c.Match?.FoundReport?.UserId == userId;

    private static int? GetOtherUserId(Conversation c, int senderId) =>
        c.Match?.LostReport?.UserId == senderId
            ? c.Match?.FoundReport?.UserId
            : c.Match?.LostReport?.UserId;

    private static Error ToError(FluentValidation.Results.ValidationResult v) =>
        new("Validation", string.Join(" | ", v.Errors.Select(e => e.ErrorMessage)));

    private static MessageDtos MapToDto(Message m) => new() {
        Id = m.Id,
        ConversationId = m.ConversationId,
        SenderId = m.SenderId,
        Content = m.Content,
        SentAt = m.SentAt,
        IsRead = m.IsRead ?? false
    };
}