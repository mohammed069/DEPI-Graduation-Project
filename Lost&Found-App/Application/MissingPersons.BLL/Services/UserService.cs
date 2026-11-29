using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.Services

{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IValidator<UpdateUserProfileDto> _profileValidator;
        private readonly IValidator<UserLocationPreferenceDto> _locationValidator;
        private readonly IValidator<SubmitUserVerificationDto> _verificationValidator;

        public UserService(
            IUserRepository repo,
            IValidator<UpdateUserProfileDto> profileValidator,
            IValidator<UserLocationPreferenceDto> locationValidator,
            IValidator<SubmitUserVerificationDto> verificationValidator)
        {
            _repo = repo;
            _profileValidator = profileValidator;
            _locationValidator = locationValidator;
            _verificationValidator = verificationValidator;
        }

        // ========== User Profile ==========

        public async Task<Result<UserProfileDto>> GetProfileAsync(int userId)
        {
            var user = await _repo.GetByIdAsync(userId);

            if (user == null)
                return Result<UserProfileDto>.Failure(
                    new Error("User.NotFound", "User not found."));

            return Result<UserProfileDto>.Success(new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                ProfileImageUrl = user.ProfileImageUrl
            });
        }

        public async Task<Result> UpdateProfileAsync(
            int userId, UpdateUserProfileDto dto)
        {
            var validation = await _profileValidator.ValidateAsync(dto);

            if (!validation.IsValid)
                return Result.Failure(
                    new Error("Validation", string.Join(" | ",
                        validation.Errors.Select(e => e.ErrorMessage))));

            var user = await _repo.GetByIdAsync(userId);

            if (user == null)
                return Result.Failure(
                    new Error("User.NotFound", "User not found."));

            user.FullName = dto.FullName?.Trim();
            user.ProfileImageUrl = dto.ProfileImageUrl?.Trim();

            try
            {
                _repo.Update(user);
                await _repo.SaveChangesAsync();
                return Result.Success();
            }
            catch (DbUpdateException)
            {
                return Result.Failure(
                    new Error("User.SaveFailed", "Could not update user profile."));
            }
        }

        // ========== User Location Preference ==========

        public async Task<Result<UserLocationPreferenceDto>>
            GetLocationPreferenceAsync(int userId)
        {
            var preference = await _repo.GetLocationPreferenceAsync(userId);

            if (preference == null)
                return Result<UserLocationPreferenceDto>.Failure(
                    new Error("Location.NotFound", "Location preference not found."));

            return Result<UserLocationPreferenceDto>.Success(
                new UserLocationPreferenceDto
                {
                    Latitude = preference.Latitude,
                    Longitude = preference.Longitude,
                    RadiusKm = preference.RadiusKm,
                    NotifyEnabled = preference.NotifyEnabled
                });
        }

        public async Task<Result> UpdateLocationPreferenceAsync(
            int userId, UserLocationPreferenceDto dto)
        {
            var validation = await _locationValidator.ValidateAsync(dto);

            if (!validation.IsValid)
                return Result.Failure(
                    new Error("Validation", string.Join(" | ",
                        validation.Errors.Select(e => e.ErrorMessage))));

            var user = await _repo.GetByIdAsync(userId);

            if (user == null)
                return Result.Failure(
                    new Error("User.NotFound", "User not found."));

            var preference = await _repo.GetLocationPreferenceAsync(userId);

            if (preference == null)
            {
                preference = new UserLocationPreference
                {
                    UserId = userId,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    RadiusKm = dto.RadiusKm,
                    NotifyEnabled = dto.NotifyEnabled
                };

                await _repo.AddLocationPreferenceAsync(preference);
            }
            else
            {
                preference.Latitude = dto.Latitude;
                preference.Longitude = dto.Longitude;
                preference.RadiusKm = dto.RadiusKm;
                preference.NotifyEnabled = dto.NotifyEnabled;

                _repo.UpdateLocationPreference(preference);
            }

            try
            {
                await _repo.SaveChangesAsync();
                return Result.Success();
            }
            catch (DbUpdateException)
            {
                return Result.Failure(
                    new Error("Location.SaveFailed",
                        "Could not save location preference."));
            }
        }

        // ========== User Verification ==========

        public async Task<Result<List<UserVerificationDto>>>
            GetMyVerificationsAsync(int userId)
        {
            var verifications =
                await _repo.GetVerificationsByUserIdAsync(userId);

            var result = verifications.Select(v => new UserVerificationDto
            {
                Id = v.Id,
                Method = v.Method,
                Status = v.Status,
                DocumentUrl = v.DocumentUrl,
                ReviewedAt = v.ReviewedAt
            }).ToList();

            return Result<List<UserVerificationDto>>.Success(result);
        }

        public async Task<Result> SubmitVerificationAsync(
            int userId, SubmitUserVerificationDto dto)
        {
            var validation = await _verificationValidator.ValidateAsync(dto);

            if (!validation.IsValid)
                return Result.Failure(
                    new Error("Validation", string.Join(" | ",
                        validation.Errors.Select(e => e.ErrorMessage))));

            var user = await _repo.GetByIdAsync(userId);

            if (user == null)
                return Result.Failure(
                    new Error("User.NotFound", "User not found."));

            var verification = new UserVerification
            {
                UserId = userId,
                Method = dto.Method.Trim(),
                DocumentUrl = dto.DocumentUrl.Trim(),
                Status = "Pending"
            };

            try
            {
                await _repo.AddVerificationAsync(verification);
                await _repo.SaveChangesAsync();

                return Result.Success();
            }
            catch (DbUpdateException)
            {
                return Result.Failure(
                    new Error("Verification.SaveFailed",
                        "Could not submit verification request."));
            }
        }
    }









}
