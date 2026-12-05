using MissingPersons.DAL.Models;

namespace MissingPersons.DAL.Repositories;

public interface IMatchRepository {
    Task<Match?> GetByIdAsync(int id);
    Task<Match?> GetByIdWithDetailsAsync(int id);
    Task<List<Match>> GetByReportIdAsync(int reportId);
    Task<List<Match>> GetByUserIdAsync(int userId);
    Task<List<Report>> GetCandidateReportsAsync(int excludeReportId, string oppositeReportType, string targetType);
    Task<bool> ExistsAsync(int lostReportId, int foundReportId);
    Task AddAsync(Match match);
    Task AddRangeAsync(IEnumerable<Match> matches);
    void Update(Match match);
    Task AddConversationAsync(Conversation conversation);
    Task<int> SaveChangesAsync();
}