
using MissingPersons.DAL.Models;

namespace MissingPersons.DAL.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<ItemCategory>> GetAllAsync();
        Task<ItemCategory?>GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> HasChildrenAsync(int id);
        Task<bool> NameExistsUnderParentAsync(string name, int? parentId, int? excludeId = null);
        Task AddAsync(ItemCategory category);
        void Update(ItemCategory category);
        void Delete(ItemCategory category);
        Task<int> SaveChangesAsync();
    }
}
