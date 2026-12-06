using Microsoft.AspNetCore.Mvc.Rendering;

namespace MissingPersons.MVC.Models;

public class CategoriesViewModel
{
    // كل التصنيفات بشكل: Electronics > Mobile Phones
    public List<SelectListItem> Items { get; set; } = new();
}

public class EditCategoryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int? ParentCategoryId { get; set; }
    public List<SelectListItem> Parents { get; set; } = new();
}
