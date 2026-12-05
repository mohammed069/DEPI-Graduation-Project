namespace MissingPersons.BLL.Services;

public interface IMatchService {
    Task<Result<int>> GenerateMatchesForReportAsync(int reportId);
    Task<Result<MatchDto>> GetByIdAsync(int matchId);
    Task<Result<List<MatchDto>>> GetByReportIdAsync(int reportId);
    Task<Result<List<MatchDto>>> GetMyMatchesAsync(int userId);
    Task<Result<int>> AcceptAsync(int matchId, int userId);
    Task<Result> RejectAsync(int matchId, int userId);
}