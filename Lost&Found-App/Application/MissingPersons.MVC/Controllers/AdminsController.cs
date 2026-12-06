using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using MissingPersons.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using MissingPersons.BLL.DTOs;
using MissingPersons.BLL.Services;

namespace MissingPersons.MVC.Controllers;

[Authorize(Roles = AppRole.Admin)]
public class AdminsController : BaseController
{
    private readonly IAdminService _adminService;
    private readonly IReportFlagService _flagService;
    private readonly ICategoryService _categoryService;

    public AdminsController(
        IAdminService adminService,
        IReportFlagService flagService,
        ICategoryService categoryService)
    {
        _adminService = adminService;
        _flagService = flagService;
        _categoryService = categoryService;
    }

    // ================= Overview =================

    public async Task<IActionResult> Index()
    {
        var result = await _adminService.GetOverviewAsync();
        if (result.IsFailure)
        {
            SetErrorMessage(result.Error.Description);
            return RedirectToAction("Index", "Home");
        }

        return View(result.Value);
    }

    // ================= KYC =================

    public async Task<IActionResult> Verifications()
    {
        var result = await _adminService.GetPendingVerificationsAsync();
        if (result.IsFailure)
            return HandleFailure(result);

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewVerification(int id, bool approve)
    {
        var result = await _adminService.ReviewVerificationAsync(id, CurrentUserId, approve);

        if (result.IsFailure)
            SetErrorMessage(result.Error.Description);
        else
            SetSuccessMessage(approve ? "Verification approved." : "Verification rejected.");

        return RedirectToAction(nameof(Verifications));
    }
    // ================= Flags =================

    public async Task<IActionResult> Flags()
    {
        var result = await _flagService.GetPendingAsync();
        if (result.IsFailure)
            return HandleFailure(result);

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewFlag(int id, string status)
    {
        var result = await _flagService.ReviewAsync(
            id, CurrentUserId, new ReviewReportFlagDto { Status = status });

        if (result.IsFailure)
            SetErrorMessage(result.Error.Description);
        else
            SetSuccessMessage("The flag was reviewed.");

        return RedirectToAction(nameof(Flags));
    }
    // ================= Categories =================

    public async Task<IActionResult> Categories()
    {
        var result = await _categoryService.GetTreeAsync();
        if (result.IsFailure)
            return HandleFailure(result);

        var vm = new CategoriesViewModel();
        FlattenAll(result.Value!, string.Empty, vm.Items, null);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(string name, int? parentCategoryId)
    {
        var result = await _categoryService.CreateAsync(new CreateCategoryDto
        {
            Name = name?.Trim() ?? string.Empty,
            ParentCategoryId = parentCategoryId
        });

        if (result.IsFailure)
            SetErrorMessage(result.Error.Description);
        else
            SetSuccessMessage("Category created.");

        return RedirectToAction(nameof(Categories));
    }

    [HttpGet]
    public async Task<IActionResult> EditCategory(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category.IsFailure)
        {
            SetErrorMessage(category.Error.Description);
            return RedirectToAction(nameof(Categories));
        }

        var tree = await _categoryService.GetTreeAsync();

        var vm = new EditCategoryViewModel
        {
            Id = category.Value!.Id,
            Name = category.Value.Name,
            ParentCategoryId = category.Value.ParentCategoryId
        };

        if (tree.IsSuccess)
            FlattenAll(tree.Value!, string.Empty, vm.Parents, id); // نستبعد التصنيف نفسه وأبناءه

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(int id, EditCategoryViewModel vm)
    {
        var result = await _categoryService.UpdateAsync(id, new UpdateCategoryDto
        {
            Name = vm.Name?.Trim() ?? string.Empty,
            ParentCategoryId = vm.ParentCategoryId
        });

        if (result.IsFailure)
        {
            SetErrorMessage(result.Error.Description);
            return RedirectToAction(nameof(EditCategory), new { id });
        }

        SetSuccessMessage("Category updated.");
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var result = await _categoryService.DeleteAsync(id);

        if (result.IsFailure)
            SetErrorMessage(result.Error.Description);
        else
            SetSuccessMessage("Category deleted.");

        return RedirectToAction(nameof(Categories));
    }

    // بيحوّل الشجرة لقايمة مسطّحة (Electronics > Mobile Phones)
    private static void FlattenAll(
        List<CategoryDto> nodes, string prefix, List<SelectListItem> target, int? excludeId)
    {
        foreach (var node in nodes)
        {
            if (node.Id == excludeId) continue;

            target.Add(new SelectListItem(prefix + node.Name, node.Id.ToString()));
            FlattenAll(node.Children, prefix + node.Name + " > ", target, excludeId);
        }
    }
}
