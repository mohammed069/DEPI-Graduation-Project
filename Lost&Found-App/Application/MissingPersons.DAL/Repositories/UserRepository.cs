using Microsoft.EntityFrameworkCore;
using MissingPersons.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LostFoundContext _context;

        public UserRepository(LostFoundContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
        }





        public async Task<UserLocationPreference?> GetLocationPreferenceAsync(int userId)
        {
            return await _context.UserLocationPreferences
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task AddLocationPreferenceAsync(UserLocationPreference preference)
        {
            await _context.UserLocationPreferences.AddAsync(preference);
        }

        public void UpdateLocationPreference(UserLocationPreference preference)
        {
            _context.UserLocationPreferences.Update(preference);
        }





        public async Task<List<UserVerification>> GetVerificationsByUserIdAsync(int userId)
        {
            return await _context.UserVerifications
                .Where(v => v.UserId == userId)
                .ToListAsync();
        }

        public async Task AddVerificationAsync(UserVerification verification)
        {
            await _context.UserVerifications.AddAsync(verification);
        }


        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

    }




}

