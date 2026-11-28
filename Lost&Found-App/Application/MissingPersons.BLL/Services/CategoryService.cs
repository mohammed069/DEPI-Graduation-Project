using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    private readonly IValidator<CreateCategoryDto> _createValidator;
    private readonly IValidator<UpdateCategoryDto> _updateValidator;

    public CategoryService(
        ICategoryRepository repo,
        IValidator<CreateCategoryDto> createValidator,
        IValidator<UpdateCategoryDto> updateValidator)
    {
        _repo = repo;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    // Read
    public async Task<Result<List<CategoryDto>>> GetTreeAsync()
    {
        var all = await _repo.GetAllAsync();

        var lookup = all.ToDictionary(c => c.Id, c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name ?? "",
            ParentCategoryId = c.ParentCategoryId
        });

        var roots = new List<CategoryDto>();
        foreach (var item in lookup.Values)
        {
            if (item.ParentCategoryId.HasValue &&
                lookup.TryGetValue(item.ParentCategoryId.Value, out var parent))
                parent.Children.Add(item);
            else
                roots.Add(item);
        }

        return Result<List<CategoryDto>>.Success(roots);
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category == null)
            return Result<CategoryDto>.Failure(NotFound);

        return Result<CategoryDto>.Success(new CategoryDto
        {
            Id = category.Id,
            Name = category.Name ?? "",
            ParentCategoryId = category.ParentCategoryId
        });
    }

    // Creat
    public async Task<Result<int>> CreateAsync(CreateCategoryDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return Result<int>.Failure(ToError(validation));

        if (dto.ParentCategoryId.HasValue &&
            !await _repo.ExistsAsync(dto.ParentCategoryId.Value))
            return Result<int>.Failure(ParentNotFound);

        var name = dto.Name.Trim();
        if (await _repo.NameExistsUnderParentAsync(name, dto.ParentCategoryId))
            return Result<int>.Failure(Duplicate);

        var category = new ItemCategory
        {
            Name = name,
            ParentCategoryId = dto.ParentCategoryId
        };

        try
        {
            await _repo.AddAsync(category);
            await _repo.SaveChangesAsync();
            return Result<int>.Success(category.Id);
        }
        catch (DbUpdateException)
        {
            return Result<int>.Failure(
                new Error("Category.SaveFailed", "Could not save the category."));
        }
    }
    // update
    public async Task<Result> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return Result.Failure(ToError(validation));

        var category = await _repo.GetByIdAsync(id);
        if (category == null)
            return Result.Failure(NotFound);

        if (dto.ParentCategoryId.HasValue)
        {
            if (!await _repo.ExistsAsync(dto.ParentCategoryId.Value))
                return Result.Failure(ParentNotFound);

            if (await CreatesLoopAsync(id, dto.ParentCategoryId.Value))
                return Result.Failure(
                    new Error("Category.Loop", "A category can't be moved under itself or its own child."));
        }

        var name = dto.Name.Trim();
        if (await _repo.NameExistsUnderParentAsync(name, dto.ParentCategoryId, id))
            return Result.Failure(Duplicate);

        category.Name = name;
        category.ParentCategoryId = dto.ParentCategoryId;

        try
        {
            _repo.Update(category);
            await _repo.SaveChangesAsync();
            return Result.Success();
        }
        catch (DbUpdateException)
        {
            return Result.Failure(
                new Error("Category.SaveFailed", "Can't update the category."));
        }
    }

    // delete
    public async Task<Result> DeleteAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category == null)
            return Result.Failure(NotFound);

        if (await _repo.HasChildrenAsync(id))
            return Result.Failure(
                new Error("Category.HasChildren", "Delete or move the sub-categories first."));

        try
        {
            _repo.Delete(category);
            await _repo.SaveChangesAsync();
            return Result.Success();
        }
        catch (DbUpdateException)
        {
            return Result.Failure(
                new Error("Category.InUse", "This category is used by existing reports."));
        }
    }

    // helper
    private static readonly Error NotFound =
        new("Category.NotFound", "Category not found.");

    private static readonly Error ParentNotFound =
        new("Category.ParentNotFound", "Parent category not found.");

    private static readonly Error Duplicate =
        new("Category.Duplicate", "A category with this name already exists here.");

    private static Error ToError(FluentValidation.Results.ValidationResult v) =>
        new("Validation", string.Join(" | ", v.Errors.Select(e => e.ErrorMessage)));

    private async Task<bool> CreatesLoopAsync(int categoryId, int newParentId)
    {
        int? current = newParentId;
        while (current.HasValue)
        {
            if (current.Value == categoryId)
                return true;

            var parent = await _repo.GetByIdAsync(current.Value);
            current = parent?.ParentCategoryId;
        }
        return false;
    }
}