using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MissingPersons.BLL.DTOs;
using MissingPersons.BLL.Services;
using MissingPersons.MVC.Helpers;

namespace MissingPersons.MVC.Controllers;

[Authorize]
public class ProfileController : BaseController {
    private readonly IUserService _userService;
    private readonly ImageUploader _imageUploader;

    public ProfileController(
        IUserService userService,
        ImageUploader imageUploader) {
        _userService = userService;
        _imageUploader = imageUploader;
    }

    [HttpGet]
    public async Task<IActionResult> Index() {
        var result = await _userService.GetProfileAsync(CurrentUserId);

        if(result.IsFailure) {
            SetErrorMessage(result.Error.Description);
            return RedirectToAction("Index", "Home");
        }

        return View(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> Edit() {
        var result = await _userService.GetProfileAsync(CurrentUserId);

        if(result.IsFailure) {
            SetErrorMessage(result.Error.Description);
            return RedirectToAction(nameof(Index));
        }

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        UpdateUserProfileDto dto,
        IFormFile? profileImage) {
        var currentProfile = await _userService.GetProfileAsync(CurrentUserId);

        if(currentProfile.IsFailure) {
            SetErrorMessage(currentProfile.Error.Description);
            return RedirectToAction(nameof(Index));
        }

        var oldImageUrl = currentProfile.Value!.ProfileImageUrl;

        if(profileImage != null && profileImage.Length > 0) {
            var upload = await _imageUploader.SaveAsync(
                new List<IFormFile> { profileImage },
                "profiles");

            if(upload.IsFailure) {
                ModelState.AddModelError(string.Empty, upload.Error.Description);
                return View(currentProfile.Value);
            }

            dto.ProfileImageUrl = upload.Value!.First();
        } else {
            dto.ProfileImageUrl = oldImageUrl;
        }

        var result = await _userService.UpdateProfileAsync(CurrentUserId, dto);

        if(result.IsFailure) {
            if(profileImage != null && profileImage.Length > 0)
                _imageUploader.Delete(new List<string> { dto.ProfileImageUrl! });

            ModelState.AddModelError(string.Empty, result.Error.Description);
            return View(currentProfile.Value);
        }

        if(profileImage != null &&
            profileImage.Length > 0 &&
            !string.IsNullOrEmpty(oldImageUrl) &&
            oldImageUrl.StartsWith("/images/profiles/")) {
            _imageUploader.Delete(new List<string> { oldImageUrl });
        }

        SetSuccessMessage("Profile updated successfully.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> LocationPreferences() {
        var result = await _userService.GetLocationPreferenceAsync(CurrentUserId);

        if(result.IsFailure) {
            return View("LocationPreference", new UserLocationPreferenceDto {
                RadiusKm = 10,
                NotifyEnabled = true
            });
        }

        return View("LocationPreference", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LocationPreferences(UserLocationPreferenceDto dto) {
        var result = await _userService.UpdateLocationPreferenceAsync(CurrentUserId, dto);

        if(result.IsFailure) {
            ModelState.AddModelError(string.Empty, result.Error.Description);
            return View("LocationPreference", dto);
        }

        SetSuccessMessage("Location preferences updated successfully.");
        return RedirectToAction(nameof(LocationPreferences));
    }

    [HttpGet]
    public async Task<IActionResult> Verification() {
        var result = await _userService.GetMyVerificationsAsync(CurrentUserId);

        if(result.IsFailure) {
            SetErrorMessage(result.Error.Description);
            return RedirectToAction(nameof(Index));
        }

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verification(string method, IFormFile? document) {
        if(document == null || document.Length == 0) {
            ModelState.AddModelError(string.Empty, "Please upload your identity document.");
            return await ReturnVerificationViewAsync();
        }

        var upload = await _imageUploader.SaveAsync(
            new List<IFormFile> { document },
            "verifications");

        if(upload.IsFailure) {
            ModelState.AddModelError(string.Empty, upload.Error.Description);
            return await ReturnVerificationViewAsync();
        }

        var dto = new SubmitUserVerificationDto {
            Method = method,
            DocumentUrl = upload.Value!.First()
        };

        var result = await _userService.SubmitVerificationAsync(CurrentUserId, dto);

        if(result.IsFailure) {
            _imageUploader.Delete(upload.Value!);
            ModelState.AddModelError(string.Empty, result.Error.Description);
            return await ReturnVerificationViewAsync();
        }

        SetSuccessMessage("Verification request submitted successfully.");
        return RedirectToAction(nameof(Verification));
    }

    private async Task<IActionResult> ReturnVerificationViewAsync() {
        var result = await _userService.GetMyVerificationsAsync(CurrentUserId);
        return View("Verification", result.Value ?? new List<UserVerificationDto>());
    }
}