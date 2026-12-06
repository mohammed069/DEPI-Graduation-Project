using System;
using System.Collections.Generic;
using System.Text;
using MissingPersons.DAL.Models;

namespace MissingPersons.DAL.Repositories
{
    public interface INotificationRepository
    {
        Task<Notification?> GetByIdAsync(int id);
        Task<List<Notification>> GetByUserIdAsync(int userId);
        Task<List<Notification>> GetUnreadByUserIdAsync(int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task AddAsync(Notification notification);
        void Update(Notification notification);
        Task<int> SaveChangesAsync();
    }
}
