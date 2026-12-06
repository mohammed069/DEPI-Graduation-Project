using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MissingPersons.BLL.DTOs;
using MissingPersons.DAL.Models;
using MissingPersons.DAL.Repositories;

namespace MissingPersons.BLL.Services
{
    public class NotificationService:INotificationService
    {
        private readonly INotificationRepository _repo;

        public NotificationService(INotificationRepository repo)
        {
            _repo = repo;
        }

        public async Task<Result<int>> CreateAsync(CreateNotificationDtos dto)
        {
            if (dto.UserId <= 0)
                return Result<int>.Failure(new Error("Notification.User", "User is required."));

            if (string.IsNullOrWhiteSpace(dto.Message))
                return Result<int>.Failure(new Error("Notification.Message", "Message is required."));

            var notification = new Notification
            {
                UserId = dto.UserId,
                Type = dto.Type,
                Message = dto.Message.Trim(),
                ReferenceType = dto.ReferenceType,
                ReferenceId = dto.ReferenceId,
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            try
            {
                await _repo.AddAsync(notification);
                await _repo.SaveChangesAsync();
                return Result<int>.Success(notification.Id);
            }
            catch (DbUpdateException)
            {
                return Result<int>.Failure(
                    new Error("Notification.SaveFailed", "Couldn't save the notification."));
            }
        }
        public async Task<Result<List<NotificationDtos>>> GetMyAsync(int userId)
        {
            var list = await _repo.GetByUserIdAsync(userId);
            return Result<List<NotificationDtos>>.Success(list.Select(MapToDto).ToList());
        }

        public async Task<Result<int>> GetUnreadCountAsync(int userId)
        {
            return Result<int>.Success(await _repo.GetUnreadCountAsync(userId));
        }

        public async Task<Result> MarkAsReadAsync(int notificationId, int userId)
        {
            var n = await _repo.GetByIdAsync(notificationId);
            if (n == null)
                return Result.Failure(new Error("Notification.NotFound", "Notification not found."));

            if (n.UserId != userId)
                return Result.Failure(new Error("Notification.Forbidden", "This notification isn't yours."));

            if (n.IsRead == true)
                return Result.Success();

            n.IsRead = true;

            try
            {
                _repo.Update(n);
                await _repo.SaveChangesAsync();
                return Result.Success();
            }
            catch (DbUpdateException)
            {
                return Result.Failure(
                    new Error("Notification.SaveFailed", "Couldn't update the notification."));
            }
        }

        public async Task<Result> MarkAllAsReadAsync(int userId)
        {
            var unread = await _repo.GetUnreadByUserIdAsync(userId);
            foreach (var n in unread)
                n.IsRead = true;

            try
            {
                await _repo.SaveChangesAsync();
                return Result.Success();
            }
            catch (DbUpdateException)
            {
                return Result.Failure(
                    new Error("Notification.SaveFailed", "Couldn't update the notifications."));
            }
        }

        private static NotificationDtos MapToDto(Notification n) => new()
        {
            Id = n.Id,
            UserId = n.UserId,
            Type = n.Type,
            Message = n.Message,
            ReferenceType = n.ReferenceType,
            ReferenceId = n.ReferenceId,
            IsRead = n.IsRead ?? false,
            CreatedAt = n.CreatedAt
        };
    }

}
