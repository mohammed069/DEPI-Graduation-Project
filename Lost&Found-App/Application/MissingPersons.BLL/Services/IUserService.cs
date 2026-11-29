using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.Services
{
    public interface IUserService
    {


        // User Profile
        Task<Result<UserProfileDto>> GetProfileAsync(int userId);
        Task<Result> UpdateProfileAsync(int userId, UpdateUserProfileDto dto);

        // User Location Preference
        Task<Result<UserLocationPreferenceDto>> GetLocationPreferenceAsync(int userId);
        Task<Result> UpdateLocationPreferenceAsync(int userId, UserLocationPreferenceDto dto);

        // User Verification
        Task<Result> SubmitVerificationAsync(int userId, SubmitUserVerificationDto dto);
        Task<Result<List<UserVerificationDto>>> GetMyVerificationsAsync(int userId);
    }



}

