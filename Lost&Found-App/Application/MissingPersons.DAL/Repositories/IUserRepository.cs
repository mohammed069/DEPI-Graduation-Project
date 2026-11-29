using MissingPersons.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.DAL.Repositories
{
    public interface IUserRepository
    {
        // User Profile
        Task<User?> GetByIdAsync(int userId);
        void Update(User user);

        // User Location Preference
        Task<UserLocationPreference?> GetLocationPreferenceAsync(int userId);
        Task AddLocationPreferenceAsync(UserLocationPreference preference);
        void UpdateLocationPreference(UserLocationPreference preference);


        // User Verification
        Task<List<UserVerification>> GetVerificationsByUserIdAsync(int userId);
        Task AddVerificationAsync(UserVerification verification);




        Task<int> SaveChangesAsync();


    }


}


