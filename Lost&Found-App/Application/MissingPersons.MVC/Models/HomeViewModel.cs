using MissingPersons.BLL.DTOs;

namespace MissingPersons.MVC.Models;

public class HomeViewModel {
    public ReportFilterDto Filter { get; set; } = new();
    public PagedResult<ReportDto> Reports { get; set; } = new();
}