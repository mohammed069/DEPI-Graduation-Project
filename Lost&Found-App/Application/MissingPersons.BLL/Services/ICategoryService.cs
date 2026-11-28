using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.Services
{
    public interface ICategoryService
    {
        Task<Result<List<CategoryDto>>> GetTreeAsync();
        Task<Result<CategoryDto>> GetByIdAsync(int id);
        Task<Result<int>> CreateAsync(CreateCategoryDto dto);
        Task<Result> UpdateAsync(int id, UpdateCategoryDto dto);
        Task<Result> DeleteAsync(int id);
    }
}
