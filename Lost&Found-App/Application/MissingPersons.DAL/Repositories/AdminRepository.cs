using Microsoft.EntityFrameworkCore;
using MissingPersons.DAL.Models;

namespace MissingPersons.DAL.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly LostFoundContext _context;

    public AdminRepository(LostFoundContext context)
    {
        _context = context;
    }

    // ===== إحصائيات =====

    public async Task<int> CountUsersAsync()
    {
        return await _context.Users.CountAsync(u => u.IsDeleted != true);
    }

    public async Task<int> CountVerifiedUsersAsync()
    {
        return await _context.Users.CountAsync(u => u.IsDeleted != true && u.IsVerified == true);
    }

    public async Task<int> CountMatchesAsync()
    {
        return await _context.Matches.CountAsync();
    }

    public async Task<int> CountPendingVerificationsAsync()
    {
        return await _context.UserVerifications.CountAsync(v => v.Status == "Pending");
    }

    public async Task<int> CountPendingFlagsAsync()
    {
        return await _context.ReportFlags.CountAsync(f => f.Status == "Pending");
    }

    public async Task<Dictionary<string, int>> CountReportsByStatusAsync()
    {
        var rows = await _context.Reports
            .Where(r => r.IsDeleted != true)
            .GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(x => x.Status ?? "Unknown", x => x.Count);
    }

    // ===== التوثيق (KYC) =====

    public async Task<List<UserVerification>> GetPendingVerificationsAsync()
    {
        return await _context.UserVerifications
            .Include(v => v.User)
            .Where(v => v.Status == "Pending")
            .OrderBy(v => v.Id)
            .ToListAsync();
    }

    public async Task<UserVerification?> GetVerificationByIdAsync(int id)
    {
        return await _context.UserVerifications
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
