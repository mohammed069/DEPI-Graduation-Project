using Microsoft.EntityFrameworkCore;
using MissingPersons.DAL.Models;
namespace MissingPersons.DAL.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly LostFoundContext _context;

        public CategoryRepository(LostFoundContext context)
        {
            _context = context;
        }

        public async Task<List<ItemCategory>> GetAllAsync()
        {
            return await _context.ItemCategories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<ItemCategory?> GetByIdAsync(int id)
        {
            return await _context.ItemCategories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.ItemCategories.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> HasChildrenAsync(int id)
        {
            return await _context.ItemCategories.AnyAsync(c => c.ParentCategoryId == id);
        }

        public async Task<bool> NameExistsUnderParentAsync(string name, int? parentId, int? excludeId = null)
        {
            return await _context.ItemCategories.AnyAsync(c =>
                c.Name == name && c.ParentCategoryId == parentId && c.Id != excludeId);
        }

        public async Task AddAsync(ItemCategory category)
        {
            await _context.ItemCategories.AddAsync(category);
        }

        public void Update(ItemCategory category)
        {
            _context.ItemCategories.Update(category);
        }

        public void Delete(ItemCategory category)
        {
            _context.ItemCategories.Remove(category);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
