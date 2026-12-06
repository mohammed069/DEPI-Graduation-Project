namespace MissingPersons.BLL.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _repo;

    public AdminService(IAdminRepository repo)
    {
        _repo = repo;
    }

    public async Task<Result<AdminOverviewDto>> GetOverviewAsync()
    {
        // بنستدعيهم واحد ورا التاني (الـDbContext مينفعش يتستخدم بالتوازي)
        var dto = new AdminOverviewDto
        {
            TotalUsers = await _repo.CountUsersAsync(),
            VerifiedUsers = await _repo.CountVerifiedUsersAsync(),
            TotalMatches = await _repo.CountMatchesAsync(),
            PendingVerifications = await _repo.CountPendingVerificationsAsync(),
            PendingFlags = await _repo.CountPendingFlagsAsync(),
            ReportsByStatus = await _repo.CountReportsByStatusAsync()
        };

        return Result<AdminOverviewDto>.Success(dto);
    }

    public async Task<Result<List<PendingVerificationDto>>> GetPendingVerificationsAsync()
    {
        var items = await _repo.GetPendingVerificationsAsync();

        var list = items.Select(v => new PendingVerificationDto
        {
            Id = v.Id,
            UserId = v.UserId,
            FullName = v.User?.FullName,
            Email = v.User?.Email,
            Method = v.Method,
            DocumentUrl = v.DocumentUrl
        }).ToList();

        return Result<List<PendingVerificationDto>>.Success(list);
    }

    public async Task<Result> ReviewVerificationAsync(int verificationId, int adminId, bool approve)
    {
        var verification = await _repo.GetVerificationByIdAsync(verificationId);

        if (verification == null)
            return Result.Failure(new Error("Verification.NotFound", "Verification request not found."));

        // مينفعش نراجع طلب اتراجع قبل كده
        if (verification.Status != "Pending")
            return Result.Failure(new Error("Verification.AlreadyReviewed", "This request was already reviewed."));

        verification.Status = approve ? "Approved" : "Rejected";
        verification.ReviewedByAdminId = adminId;
        verification.ReviewedAt = DateTime.Now;

        // لو اتقبل، المستخدم يبقى موثّق
        if (approve && verification.User != null)
            verification.User.IsVerified = true;

        try
        {
            await _repo.SaveChangesAsync();
            return Result.Success();
        }
        catch (DbUpdateException)
        {
            return Result.Failure(new Error("Verification.SaveFailed", "Could not save the review."));
        }
    }
}