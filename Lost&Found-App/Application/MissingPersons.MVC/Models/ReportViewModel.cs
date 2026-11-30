using Microsoft.AspNetCore.Mvc.Rendering;
using MissingPersons.BLL.DTOs;

namespace MissingPersons.MVC.Models;

public class CreateReportViewModel
{
    public string ReportType { get; set; } = "Lost";    // Lost / Found
    public string TargetType { get; set; } = "Item";    // Person / Item

    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime EventDate { get; set; } = DateTime.Now;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }

    public PersonDetailDto? PersonDetail { get; set; } = new();
    public ItemDetailDto? ItemDetail { get; set; } = new();

    // الصور اللي المستخدم بيرفعها
    public List<IFormFile> Images { get; set; } = new();
    public int PrimaryImageIndex { get; set; } = 0;

    // قايمة التصنيفات للـDropdown
    public List<SelectListItem> Categories { get; set; } = new();
}

public class EditReportViewModel
{
    public int Id { get; set; }
    public string TargetType { get; set; } = null!;     // للعرض بس، مينفعش يتغير

    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime EventDate { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }

    public PersonDetailDto? PersonDetail { get; set; }
    public ItemDetailDto? ItemDetail { get; set; }

    public List<SelectListItem> Categories { get; set; } = new();
}