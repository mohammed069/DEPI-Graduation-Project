using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MissingPersons.BLL.DTOs;
using MissingPersons.BLL.Models;
using MissingPersons.BLL.Services;
using MissingPersons.MVC.Helpers;

namespace MissingPersons.MVC.Controllers
{



    [Authorize]
    public class ProfileController : BaseController
    {
        // الخدمات والأدوات اللي الـ Controller محتاج يستخدمها
        private readonly IUserService _userService;
        private readonly ImageUploader _imageUploader;

        // Constructor: بنستقبل الـ UserService والـ ImageUploader عن طريق Dependency Injection
        public ProfileController(
            IUserService userService,
            ImageUploader imageUploader)
        {
            _userService = userService;
            _imageUploader = imageUploader;
        }

        // =====================================================
        // 1. USER PROFILE - عرض بيانات المستخدم
        // =====================================================

        // GET: /Profile
        // بيجيب بيانات المستخدم الحالي ويعرضها في صفحة Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await _userService.GetProfileAsync(CurrentUserId);

            if (result.IsFailure)
            {
                SetErrorMessage(result.Error.Description);
                return RedirectToAction("Index", "Home");
            }

            return View(result.Value);
        }

        // =====================================================
        // 2. EDIT PROFILE - تعديل الاسم والصورة الشخصية
        // =====================================================

        // GET: /Profile/Edit
        // بيجيب البيانات الحالية علشان تظهر في فورم التعديل
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var result = await _userService.GetProfileAsync(CurrentUserId);

            if (result.IsFailure)
            {
                SetErrorMessage(result.Error.Description);
                return RedirectToAction(nameof(Index));
            }

            return View(result.Value);
        }

        // POST: /Profile/Edit
        // بيستقبل الاسم الجديد والصورة الشخصية ويرفع الصورة لو المستخدم اختار واحدة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            UpdateUserProfileDto dto,
            IFormFile? profileImage)
        {
            // بنجيب بيانات المستخدم القديمة علشان نحافظ على الصورة لو مفيش صورة جديدة
            var currentProfile = await _userService.GetProfileAsync(CurrentUserId);

            if (currentProfile.IsFailure)
            {
                SetErrorMessage(currentProfile.Error.Description);
                return RedirectToAction(nameof(Index));
            }

            // بنحتفظ بمسار الصورة القديمة مؤقتا
            var oldImageUrl = currentProfile.Value!.ProfileImageUrl;

            // لو المستخدم اختار صورة جديدة بنرفعها
            if (profileImage != null && profileImage.Length > 0)
            {
                var upload = await _imageUploader.SaveAsync(
                    new List<IFormFile> { profileImage },
                    "profiles");

                // لو رفع الصورة فشل بنرجع لصفحة التعديل برسالة الخطأ
                if (upload.IsFailure)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        upload.Error.Description);

                    return View(currentProfile.Value);
                }

                // بنحفظ مسار الصورة الجديدة في الـ DTO
                dto.ProfileImageUrl = upload.Value!.First();
            }
            else
            {
                // لو مفيش صورة جديدة بنحتفظ بالصورة القديمة
                dto.ProfileImageUrl = oldImageUrl;
            }

            // بنبعت البيانات للـ UserService علشان يحدث بيانات المستخدم في Database
            var result = await _userService.UpdateProfileAsync(
                CurrentUserId,
                dto);

            // لو التحديث فشل بنمسح الصورة الجديدة لو كانت اترفعت
            if (result.IsFailure)
            {
                if (profileImage != null && profileImage.Length > 0)
                    _imageUploader.Delete(new List<string> { dto.ProfileImageUrl! });

                ModelState.AddModelError(
                    string.Empty,
                    result.Error.Description);

                return View(currentProfile.Value);
            }

            // بعد نجاح التحديث بنمسح الصورة القديمة لو المستخدم استبدلها
            if (profileImage != null &&
                profileImage.Length > 0 &&
                !string.IsNullOrEmpty(oldImageUrl) &&
                oldImageUrl.StartsWith("/images/profiles/"))
            {
                _imageUploader.Delete(new List<string> { oldImageUrl });
            }

            SetSuccessMessage("Profile updated successfully.");

            return RedirectToAction(nameof(Index));
        }

        // =====================================================
        // 3. LOCATION PREFERENCES - إعدادات الموقع
        // =====================================================

        // GET: /Profile/LocationPreferences
        // بيجيب إعدادات الموقع الحالية للمستخدم
        [HttpGet]
        public async Task<IActionResult> LocationPreferences()
        {
            var result = await _userService.GetLocationPreferenceAsync(CurrentUserId);

            // لو المستخدم لسه معندوش إعدادات موقع بنعرض فورم فاضي
            if (result.IsFailure)
            {
                return View(new UserLocationPreferenceDto
                {
                    RadiusKm = 10,
                    NotifyEnabled = true
                });
            }

            return View(result.Value);
        }

        // POST: /Profile/LocationPreferences
        // بيحفظ إحداثيات الموقع ونطاق البحث وإعدادات الإشعارات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LocationPreferences(
            UserLocationPreferenceDto dto)
        {
            var result = await _userService.UpdateLocationPreferenceAsync(
                CurrentUserId,
                dto);

            // لو حصل خطأ في التحديث بنعرضه للمستخدم
            if (result.IsFailure)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.Error.Description);

                return View(dto);
            }

            SetSuccessMessage("Location preferences updated successfully.");

            return RedirectToAction(nameof(LocationPreferences));
        }

        // =====================================================
        // 4. KYC / VERIFICATION - التحقق من الهوية
        // =====================================================

        // GET: /Profile/Verification
        // بيعرض طلبات التحقق السابقة وحالتها
        [HttpGet]
        public async Task<IActionResult> Verification()
        {
            var result = await _userService.GetMyVerificationsAsync(CurrentUserId);

            if (result.IsFailure)
            {
                SetErrorMessage(result.Error.Description);
                return RedirectToAction(nameof(Index));
            }

            return View(result.Value);
        }

        // POST: /Profile/Verification
        // بيستقبل مستند الهوية ويرفعه ويحفظ مساره مع طلب التحقق
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verification(
            string method,
            IFormFile? document)
        {
            // لازم المستخدم يختار مستند قبل إرسال طلب التحقق
            if (document == null || document.Length == 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please upload your identity document.");

                return await ReturnVerificationViewAsync();
            }

            // بنرفع مستند الهوية داخل مجلد verifications
            var upload = await _imageUploader.SaveAsync(
                new List<IFormFile> { document },
                "verifications");

            // لو رفع المستند فشل بنرجع رسالة الخطأ
            if (upload.IsFailure)
            {
                ModelState.AddModelError(
                    string.Empty,
                    upload.Error.Description);

                return await ReturnVerificationViewAsync();
            }

            // بنجهز DTO بالبيانات المطلوبة لإرسال طلب التحقق
            var dto = new SubmitUserVerificationDto
            {
                Method = method,
                DocumentUrl = upload.Value!.First()
            };

            // بنبعت الطلب للـ UserService علشان يتحفظ في Database
            var result = await _userService.SubmitVerificationAsync(
                CurrentUserId,
                dto);

            // لو حفظ الطلب فشل بنمسح المستند اللي اترفَع
            if (result.IsFailure)
            {
                _imageUploader.Delete(upload.Value!);

                ModelState.AddModelError(
                    string.Empty,
                    result.Error.Description);

                return await ReturnVerificationViewAsync();
            }

            SetSuccessMessage("Verification request submitted successfully.");

            return RedirectToAction(nameof(Verification));
        }

        // =====================================================
        // HELPER - إعادة تحميل طلبات التحقق عند حدوث خطأ
        // =====================================================

        // بنستخدمها علشان نرجع لنفس صفحة Verification ومعاها الطلبات السابقة
        private async Task<IActionResult> ReturnVerificationViewAsync()
        {
            var result = await _userService.GetMyVerificationsAsync(CurrentUserId);

            return View("Verification", result.Value ?? new List<UserVerificationDto>());
        }
    }
}