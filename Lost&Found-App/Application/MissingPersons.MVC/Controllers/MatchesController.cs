    using global::MissingPersons.BLL.Services;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using MissingPersons.BLL.Services;

    namespace MissingPersons.MVC.Controllers;

    [Authorize]
    public class MatchesController : BaseController
    {
        private readonly IMatchService _matchService;

        public MatchesController(IMatchService matchService)
        {
            _matchService = matchService;
        }

        // عرض كل التطابقات الخاصة بالمستخدم الحالي
        public async Task<IActionResult> Index()
        {
            var result = await _matchService.GetMyMatchesAsync(CurrentUserId);

            if (result.IsFailure)
                return HandleFailure(result);

            return View(result.Value);
        }

        // عرض تفاصيل التطابق
        public async Task<IActionResult> Details(int id)
        {
            var result = await _matchService.GetByIdAsync(id);

            if (result.IsFailure)
                return HandleFailure(result);

            var match = result.Value!;

            // نتأكد إن المستخدم صاحب أحد البلاغين
            if (match.LostReport?.UserId != CurrentUserId &&
                match.FoundReport?.UserId != CurrentUserId)
            {
                SetErrorMessage("You are not allowed to view this match.");
                return RedirectToAction(nameof(Index));
            }

            return View(match);
        }

        // قبول التطابق
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var result = await _matchService.AcceptAsync(id, CurrentUserId);

            if (result.IsFailure)
            {
                SetErrorMessage(result.Error.Description);
                return RedirectToAction(nameof(Details), new { id });
            }

            SetSuccessMessage("Match accepted successfully.");
            return RedirectToAction(nameof(Details), new { id });
        }

        // رفض التطابق
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await _matchService.RejectAsync(id, CurrentUserId);

            if (result.IsFailure)
            {
                SetErrorMessage(result.Error.Description);
                return RedirectToAction(nameof(Details), new { id });
            }

            SetSuccessMessage("Match rejected successfully.");
            return RedirectToAction(nameof(Index));
        }
    }