using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MissingPersons.BLL.DTOs;
using MissingPersons.BLL.Services;

namespace MissingPersons.MVC.Controllers;

[Authorize]
public class ChatController : BaseController
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    // عرض كل المحادثات الخاصة بالمستخدم
    public async Task<IActionResult> Index()
    {
        var result = await _chatService.GetMyConversationsAsync(CurrentUserId);

        if (result.IsFailure)
            return HandleFailure(result);

        return View(result.Value);
    }

    // فتح محادثة وعرض الرسائل
    public async Task<IActionResult> Conversation(int id)
    {
        var result = await _chatService.GetMessagesAsync(id, CurrentUserId);

        if (result.IsFailure)
            return HandleFailure(result);

        ViewBag.ConversationId = id;
        ViewBag.CurrentUserId = CurrentUserId;

        return View(result.Value);
    }

    // فتح أو إنشاء محادثة مرتبطة بتطابق
    public async Task<IActionResult> Open(int matchId)
    {
        var result = await _chatService.GetOrCreateConversationAsync(matchId);

        if (result.IsFailure)
            return HandleFailure(result);

        return RedirectToAction(
            nameof(Conversation),
            new { id = result.Value }
        );
    }

    // إرسال رسالة جديدة
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendMessage(int conversationId, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            SetErrorMessage("Message cannot be empty.");
            return RedirectToAction(nameof(Conversation), new { id = conversationId });
        }

        var dto = new SendMessageDtos
        {
            ConversationId = conversationId,
            SenderId = CurrentUserId,
            Content = content.Trim()
        };

        var result = await _chatService.SendMessageAsync(dto);

        if (result.IsFailure)
            SetErrorMessage(result.Error.Description);
        else
            SetSuccessMessage("Message sent successfully.");

        return RedirectToAction(nameof(Conversation), new { id = conversationId });
    }

    // حذف رسالة
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMessage(int id, int conversationId)
    {
        var result = await _chatService.DeleteMessageAsync(id, CurrentUserId);

        if (result.IsFailure)
            SetErrorMessage(result.Error.Description);
        else
            SetSuccessMessage("Message deleted successfully.");

        return RedirectToAction(nameof(Conversation), new { id = conversationId });
    }
}