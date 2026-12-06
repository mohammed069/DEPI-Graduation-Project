using MissingPersons.DAL.Models;

namespace MissingPersons.DAL.Repositories;

public interface IAdminRepository
{
    // إحصائيات
    Task<int> CountUsersAsync();
    Task<int> CountVerifiedUsersAsync();
    Task<int> CountMatchesAsync();
    Task<int> CountPendingVerificationsAsync();
    Task<int> CountPendingFlagsAsync();
    Task<Dictionary<string, int>> CountReportsByStatusAsync();

    // التوثيق (KYC)
    Task<List<UserVerification>> GetPendingVerificationsAsync();
    Task<UserVerification?> GetVerificationByIdAsync(int id);

    Task<int> SaveChangesAsync();
}