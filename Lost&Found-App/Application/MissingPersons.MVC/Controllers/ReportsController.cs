using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MissingPersons.BLL.Services;
using MissingPersons.MVC.Helpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using MissingPersons.BLL.DTOs;
using MissingPersons.MVC.Models;

namespace MissingPersons.MVC.Controllers;

public class ReportsController : BaseController
{
    private readonly IReportService _reportService;
    private readonly ICategoryService _categoryService;
    private readonly IReportFlagService _flagService;
    private readonly ImageUploader _imageUploader;

    public ReportsController(
        IReportService reportService,
        ICategoryService categoryService,
        IReportFlagService flagService,
        ImageUploader imageUploader)
    {
        _reportService = reportService;
        _categoryService = categoryService;
        _flagService = flagService;
        _imageUploader = imageUploader;
    }

    // HandleFailure في BaseController بيحوّل على Index، فبنوديه للصفحة الرئيسية
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Home");
    }

    // تفاصيل بلاغ (مفتوحة للجميع)
    public async Task<IActionResult> Details(int id)
    {
        var result = await _reportService.GetByIdAsync(id);
        if (result.IsFailure)
            return HandleFailure(result);

        ViewBag.IsOwner = result.Value!.UserId == CurrentUserId;
        return View(result.Value);
    }

    // بلاغاتي (لازم Login)
    [Authorize]
    public async Task<IActionResult> MyReports()
    {
        var result = await _reportService.GetMyReportsAsync(CurrentUserId);
        if (result.IsFailure)
            return HandleFailure(result);

        return View(result.Value);
    }
    // ================= Create =================

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create(string? reportType, string? targetType)
    {
        var vm = new CreateReportViewModel();

        if (reportType is "Lost" or "Found") vm.ReportType = reportType;
        if (targetType is "Person" or "Item") vm.TargetType = targetType;

        await LoadCategoriesAsync(vm.Categories);
        return View(vm);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateReportViewModel vm)
    {
        // 1) نرفع الصور الأول
        var upload = await _imageUploader.SaveAsync(vm.Images, "reports");
        if (upload.IsFailure)
            return await ReturnCreateViewAsync(vm, upload.Error.Description);

        var urls = upload.Value!;

        // 2) نبني الـDTO (التفاصيل المناسبة لنوع البلاغ بس)
        var primary = (vm.PrimaryImageIndex >= 0 && vm.PrimaryImageIndex < urls.Count)
            ? vm.PrimaryImageIndex : 0;

        var dto = new CreateReportDto
        {
            UserId = CurrentUserId,
            ReportType = vm.ReportType,
            TargetType = vm.TargetType,
            Title = vm.Title ?? string.Empty,
            Description = vm.Description ?? string.Empty,
            EventDate = vm.EventDate,
            Latitude = vm.Latitude,
            Longitude = vm.Longitude,
            Address = vm.Address,
            City = vm.City,
            PersonDetail = vm.TargetType == "Person" ? vm.PersonDetail : null,
            ItemDetail = vm.TargetType == "Item" ? vm.ItemDetail : null,
            Images = urls.Select((url, i) => new ReportImageDto
            {
                ImageUrl = url,
                IsPrimary = i == primary
            }).ToList()
        };

        // 3) ننادي الـService
        var result = await _reportService.CreateAsync(dto);

        if (result.IsFailure)
        {
            _imageUploader.Delete(urls); // نمسح الصور اللي اترفعت
            return await ReturnCreateViewAsync(vm, result.Error.Description);
        }

        SetSuccessMessage("Your report was submitted successfully.");
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }
    // ================= Edit =================

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _reportService.GetByIdAsync(id);
        if (result.IsFailure)
            return HandleFailure(result);

        var report = result.Value!;

        // بس صاحب البلاغ يقدر يعدّل
        if (report.UserId != CurrentUserId)
        {
            SetErrorMessage("You are not allowed to edit this report.");
            return RedirectToAction(nameof(Details), new { id });
        }

        var vm = new EditReportViewModel
        {
            Id = report.Id,
            TargetType = report.TargetType ?? string.Empty,
            Title = report.Title,
            Description = report.Description,
            EventDate = report.EventDate ?? DateTime.Now,
            Latitude = report.Latitude,
            Longitude = report.Longitude,
            Address = report.Address,
            City = report.City,
            PersonDetail = report.PersonDetail,
            ItemDetail = report.ItemDetail
        };

        await LoadCategoriesAsync(vm.Categories);
        return View(vm);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditReportViewModel vm)
    {
        var dto = new UpdateReportDto
        {
            Title = vm.Title ?? string.Empty,
            Description = vm.Description ?? string.Empty,
            EventDate = vm.EventDate,
            Latitude = vm.Latitude,
            Longitude = vm.Longitude,
            Address = vm.Address,
            City = vm.City,
            PersonDetail = vm.PersonDetail,
            ItemDetail = vm.ItemDetail
        };

        var result = await _reportService.UpdateAsync(id, CurrentUserId, dto);

        if (result.IsFailure)
        {
            ModelState.AddModelError(string.Empty, result.Error.Description);
            vm.Id = id;
            await LoadCategoriesAsync(vm.Categories);
            return View(vm);
        }

        SetSuccessMessage("Your report was updated successfully.");
        return RedirectToAction(nameof(Details), new { id });
    }

    // ================= Delete =================

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _reportService.DeleteAsync(id, CurrentUserId);

        if (result.IsFailure)
        {
            SetErrorMessage(result.Error.Description);
            return RedirectToAction(nameof(Details), new { id });
        }

        SetSuccessMessage("The report was deleted.");
        return RedirectToAction(nameof(MyReports));
    }
    // ================= Flag =================

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Flag(int reportId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            SetErrorMessage("Please write the reason for reporting.");
            return RedirectToAction(nameof(Details), new { id = reportId });
        }

        // مينفعش المستخدم يبلّغ عن بلاغه هو
        var report = await _reportService.GetByIdAsync(reportId);
        if (report.IsFailure)
            return HandleFailure(report);

        if (report.Value!.UserId == CurrentUserId)
        {
            SetErrorMessage("You cannot flag your own report.");
            return RedirectToAction(nameof(Details), new { id = reportId });
        }

        var result = await _flagService.CreateAsync(new CreateReportFlagDto
        {
            ReportId = reportId,
            ReportedByUserId = CurrentUserId,
            Reason = reason.Trim()
        });

        if (result.IsFailure)
            SetErrorMessage(result.Error.Description);
        else
            SetSuccessMessage("Thank you. Your report was sent to the admins for review.");

        return RedirectToAction(nameof(Details), new { id = reportId });
    }

    // ================= Helpers =================

    private async Task<IActionResult> ReturnCreateViewAsync(CreateReportViewModel vm, string error)
    {
        ModelState.AddModelError(string.Empty, error);
        await LoadCategoriesAsync(vm.Categories);
        return View(vm);
    }

    // بيحمّل التصنيفات في قايمة منسدلة (التصنيفات الفرعية بس، بشكل: Electronics > Mobile Phones)
    private async Task LoadCategoriesAsync(List<SelectListItem> target)
    {
        var result = await _categoryService.GetTreeAsync();
        if (result.IsFailure) return;

        FlattenCategories(result.Value!, string.Empty, target);
    }

    private static void FlattenCategories(
        List<CategoryDto> nodes, string prefix, List<SelectListItem> target)
    {
        foreach (var node in nodes)
        {
            if (node.Children.Count == 0)
                target.Add(new SelectListItem(prefix + node.Name, node.Id.ToString()));
            else
                FlattenCategories(node.Children, prefix + node.Name + " > ", target);
        }
    }
}