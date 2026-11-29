using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MissingPersons.BLL.DTOs;
using MissingPersons.BLL.Services;
using MissingPersons.MVC.Models;

namespace MissingPersons.MVC.Controllers;

public class HomeController : BaseController {
    private readonly IReportService _reportService;

    public HomeController(IReportService reportService) {
        _reportService = reportService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ReportFilterDto filter) {
        filter.Page = filter.Page < 1 ? 1 : filter.Page;
        filter.PageSize = 9;

        var result = await _reportService.GetPagedAsync(filter);

        var viewModel = new HomeViewModel {
            Filter = filter,
            Reports = result.IsSuccess && result.Value != null
                ? result.Value
                : new PagedResult<ReportDto>()
        };

        if(result.IsFailure) {
            SetErrorMessage(result.Error.Description);
        }

        return View(viewModel);
    }

    public IActionResult Privacy() {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}