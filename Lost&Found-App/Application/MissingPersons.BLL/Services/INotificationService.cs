using System;
using System.Collections.Generic;
using System.Text;
using MissingPersons.BLL.DTOs;

namespace MissingPersons.BLL.Services
{
    public interface  INotificationService
    {
        Task<Result<int>> CreateAsync(CreateNotificationDtos dto);
        Task<Result<List<NotificationDtos>>> GetMyAsync(int userId);
        Task<Result<int>> GetUnreadCountAsync(int userId);
        Task<Result> MarkAsReadAsync(int notification, int userId);
        Task<Result> MarkAllAsReadAsync(int userId);
    }
}
