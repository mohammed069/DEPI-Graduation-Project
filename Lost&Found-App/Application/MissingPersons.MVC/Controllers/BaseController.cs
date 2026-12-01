using Microsoft.AspNetCore.Mvc;
using MissingPersons.BLL.Models;
using System.Security.Claims;

namespace MissingPersons.MVC.Controllers;

public class BaseController : Controller
{
    // رقم المستخدم الحالي (0 لو مش عامل Login)
    protected int CurrentUserId
    {
        get
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(id, out var userId) ? userId : 0;
        }
    }

    protected void SetSuccessMessage(string message)
    {
        TempData[AppConsts.SuccessMessage] = message;
    }

    protected void SetErrorMessage(string message)
    {
        TempData[AppConsts.ErrorMessage] = message;
    }

    protected IActionResult HandleFailure(Result result)
    {
        SetErrorMessage(result.Error.Description);
        return RedirectToAction("Index");
    }
}