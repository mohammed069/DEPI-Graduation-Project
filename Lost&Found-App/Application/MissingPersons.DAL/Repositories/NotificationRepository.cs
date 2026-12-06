using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MissingPersons.DAL.Models;


namespace MissingPersons.DAL.Repositories
{
    public class NotificationRepository:INotificationRepository
    {
        private readonly LostFoundContext _context;
        public NotificationRepository(LostFoundContext context)
        {
            _context = context;
        }
        public async Task<Notification?> GetByIdAsync(int id)
        {
            return await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id);
        }
        public async Task<List<Notification>> GetByUserIdAsync(int userId)
        {
            return await _context.Notifications.AsNoTracking().Where(n => n.UserId == userId).OrderByDescending(n=> n.CreatedAt).ToListAsync();
        }
        public async Task<List<Notification>> GetUnreadByUserIdAsync(int userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId && n.IsRead != true)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && n.IsRead != true);
        }

        public async Task AddAsync(Notification notification)
        {
            await _context.Notifications.AddAsync(notification);
        }

        public void Update(Notification notification)
        {
            _context.Notifications.Update(notification);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
