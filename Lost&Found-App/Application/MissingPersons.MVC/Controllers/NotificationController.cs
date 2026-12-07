using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MissingPersons.BLL.Services;

namespace MissingPersons.MVC.Controllers;

[Authorize]
public class NotificationController : BaseController
{
    private readonly INotificationService _notificationService;

    public NotificationController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // عرض إشعارات المستخدم
    public async Task<IActionResult> Index()
    {
        var result = await _notificationService.GetMyAsync(CurrentUserId);

        if (result.IsFailure)
            return HandleFailure(result);

        return View(result.Value);
    }

    // تحديد إشعار كمقروء
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var result = await _notificationService.MarkAsReadAsync(id, CurrentUserId);

        if (result.IsFailure)
            return HandleFailure(result);

        SetSuccessMessage("Notification marked as read.");
        return RedirectToAction(nameof(Index));
    }

    // تحديد كل الإشعارات كمقروءة
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var result = await _notificationService.MarkAllAsReadAsync(CurrentUserId);

        if (result.IsFailure)
            return HandleFailure(result);

        SetSuccessMessage("All notifications marked as read.");
        return RedirectToAction(nameof(Index));
    }
}