namespace MissingPersons.BLL.Services;

public interface IAdminService
{
    Task<Result<AdminOverviewDto>> GetOverviewAsync();
    Task<Result<List<PendingVerificationDto>>> GetPendingVerificationsAsync();
    Task<Result> ReviewVerificationAsync(int verificationId, int adminId, bool approve);
}