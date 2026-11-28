using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.DTOs
{
    public class CategoryDto
    {
        public  int Id { get; set; }
        public string Name { get; set; } = null!;
        public int? ParentCategoryId {  get; set; }
        public List<CategoryDto> Children { get; set; } = new();
    }
    public class CreateCategoryDto
    {
        public string Name { get; set; } = null!;
        public int? ParentCategoryId { get; set; }
    }
    public class UpdateCategoryDto 
    {
        public string Name { get; set; } = null!; public int? ParentCategoryId { get; set; }
    }

}
