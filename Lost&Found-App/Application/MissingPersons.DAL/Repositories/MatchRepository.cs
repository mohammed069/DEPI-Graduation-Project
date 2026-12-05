using Microsoft.EntityFrameworkCore;
using MissingPersons.DAL.Models;

namespace MissingPersons.DAL.Repositories;

public class MatchRepository : IMatchRepository {
    private readonly LostFoundContext _context;

    public MatchRepository(LostFoundContext context) {
        _context = context;
    }

    public async Task<Match?> GetByIdAsync(int id) {
        return await _context.Matches
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Match?> GetByIdWithDetailsAsync(int id) {
        return await _context.Matches
            .Include(m => m.Conversation)
            .Include(m => m.LostReport!)
                .ThenInclude(r => r.PersonDetail)
            .Include(m => m.LostReport!)
                .ThenInclude(r => r.ItemDetail)
            .Include(m => m.LostReport!)
                .ThenInclude(r => r.ReportImages)
            .Include(m => m.LostReport!)
                .ThenInclude(r => r.User)
            .Include(m => m.FoundReport!)
                .ThenInclude(r => r.PersonDetail)
            .Include(m => m.FoundReport!)
                .ThenInclude(r => r.ItemDetail)
            .Include(m => m.FoundReport!)
                .ThenInclude(r => r.ReportImages)
            .Include(m => m.FoundReport!)
                .ThenInclude(r => r.User)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<Match>> GetByReportIdAsync(int reportId) {
        return await _context.Matches
            .AsNoTracking()
            .Include(m => m.Conversation)
            .Include(m => m.LostReport!)
                .ThenInclude(r => r.ReportImages)
            .Include(m => m.FoundReport!)
                .ThenInclude(r => r.ReportImages)
            .Where(m => m.LostReportId == reportId || m.FoundReportId == reportId)
            .OrderByDescending(m => m.TotalScore)
            .ToListAsync();
    }

    public async Task<List<Match>> GetByUserIdAsync(int userId) {
        return await _context.Matches
            .AsNoTracking()
            .Include(m => m.Conversation)
            .Include(m => m.LostReport!)
                .ThenInclude(r => r.ReportImages)
            .Include(m => m.FoundReport!)
                .ThenInclude(r => r.ReportImages)
            .Where(m =>
                (m.LostReport != null && m.LostReport.UserId == userId && m.LostReport.IsDeleted != true) ||
                (m.FoundReport != null && m.FoundReport.UserId == userId && m.FoundReport.IsDeleted != true))
            .OrderByDescending(m => m.TotalScore)
            .ToListAsync();
    }

    public async Task<List<Report>> GetCandidateReportsAsync(int excludeReportId, string oppositeReportType, string targetType) {
        return await _context.Reports
            .AsNoTracking()
            .Include(r => r.PersonDetail)
            .Include(r => r.ItemDetail)
            .Include(r => r.ReportImages)
            .Where(r =>
                r.Id != excludeReportId &&
                r.IsDeleted != true &&
                r.ReportType == oppositeReportType &&
                r.TargetType == targetType &&
                (r.Status == "Pending" || r.Status == "Active"))
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int lostReportId, int foundReportId) {
        return await _context.Matches
            .AnyAsync(m => m.LostReportId == lostReportId && m.FoundReportId == foundReportId);
    }

    public async Task AddAsync(Match match) {
        await _context.Matches.AddAsync(match);
    }

    public async Task AddRangeAsync(IEnumerable<Match> matches) {
        await _context.Matches.AddRangeAsync(matches);
    }

    public void Update(Match match) {
        _context.Matches.Update(match);
    }

    public async Task AddConversationAsync(Conversation conversation) {
        await _context.Conversations.AddAsync(conversation);
    }

    public async Task<int> SaveChangesAsync() {
        return await _context.SaveChangesAsync();
    }
}