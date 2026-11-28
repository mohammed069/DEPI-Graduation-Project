using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.Services
{
    public class ReportFlagService: IReportFlagService
    {
        private readonly IReportFlagRepository _repo;
        private readonly IValidator<CreateReportFlagDto> _createValidator;
        private readonly IValidator<ReviewReportFlagDto> _reviewValidator;

        public ReportFlagService(
            IReportFlagRepository repo,
            IValidator<CreateReportFlagDto> createValidator,
            IValidator<ReviewReportFlagDto> reviewValidator)
        {
            _repo = repo;
            _createValidator = createValidator;
            _reviewValidator = reviewValidator;
        }

        // ================= Create =================
        public async Task<Result<int>> CreateAsync(CreateReportFlagDto dto)
        {
            var validation = await _createValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return Result<int>.Failure(ToError(validation));

            if (!await _repo.ReportExistsAsync(dto.ReportId))
                return Result<int>.Failure(
                    new Error("Flag.ReportNotFound", "Report not found."));

            if (await _repo.UserAlreadyFlaggedAsync(dto.ReportId, dto.ReportedByUserId))
                return Result<int>.Failure(
                    new Error("Flag.Duplicate", "You already flagged this report."));

            var flag = new ReportFlag
            {
                ReportId = dto.ReportId,
                ReportedByUserId = dto.ReportedByUserId,
                Reason = dto.Reason.Trim(),
                Status = ReportConstants.Pending
            };

            try
            {
                await _repo.AddAsync(flag);
                await _repo.SaveChangesAsync();
                return Result<int>.Success(flag.Id);
            }
            catch (DbUpdateException)
            {
                return Result<int>.Failure(
                    new Error("Flag.SaveFailed", "Couldn't save the flag."));
            }
        }

        // ================= Review (admin) =================
        public async Task<Result> ReviewAsync(int flagId, int adminId, ReviewReportFlagDto dto)
        {
            var validation = await _reviewValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return Result.Failure(ToError(validation));

            var flag = await _repo.GetByIdAsync(flagId);
            if (flag == null)
                return Result.Failure(new Error("Flag.NotFound", "Flag not found."));

            if (flag.Status != ReportConstants.Pending)
                return Result.Failure(
                    new Error("Flag.AlreadyReviewed", "This flag was already reviewed."));

            flag.Status = dto.Status;
            flag.ReviewedByAdminId = adminId;
            flag.ReviewedAt = DateTime.Now;

            try
            {
                _repo.Update(flag);
                await _repo.SaveChangesAsync();
                return Result.Success();
            }
            catch (DbUpdateException)
            {
                return Result.Failure(
                    new Error("Flag.SaveFailed", "Couldn't update the flag."));
            }
        }
        // ================= Read =================
        public async Task<Result<List<ReportFlagDto>>> GetByReportAsync(int reportId)
        {
            var flags = await _repo.GetByReportIdAsync(reportId);
            return Result<List<ReportFlagDto>>.Success(flags.Select(MapToDto).ToList());
        }

        public async Task<Result<List<ReportFlagDto>>> GetPendingAsync()
        {
            var flags = await _repo.GetByStatusAsync(ReportConstants.Pending);
            return Result<List<ReportFlagDto>>.Success(flags.Select(MapToDto).ToList());
        }

        // ================= Helpers =================
        private static Error ToError(FluentValidation.Results.ValidationResult v) =>
            new("Validation", string.Join(" | ", v.Errors.Select(e => e.ErrorMessage)));

        private static ReportFlagDto MapToDto(ReportFlag f) => new()
        {
            Id = f.Id,
            ReportId = f.ReportId,
            ReportedByUserId = f.ReportedByUserId,
            Reason = f.Reason,
            Status = f.Status,
            ReviewedByAdminId = f.ReviewedByAdminId,
            ReviewedAt = f.ReviewedAt
        };
    }
}

