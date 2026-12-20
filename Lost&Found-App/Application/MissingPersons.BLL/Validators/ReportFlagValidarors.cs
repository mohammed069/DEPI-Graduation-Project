namespace MissingPersons.BLL.Validators;

public class CreateReportFlagDtoValidator : AbstractValidator<CreateReportFlagDto> {
    public CreateReportFlagDtoValidator() {
        RuleFor(x => x.ReportId).GreaterThan(0)
            .WithMessage("Report is required.");

        RuleFor(x => x.ReportedByUserId).GreaterThan(0)
            .WithMessage("User is required.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Please write the reason for the flag.")
            .Must(r => string.IsNullOrEmpty(r) || !string.IsNullOrWhiteSpace(r))
            .WithMessage("Reason cannot be only spaces.")
            .MaximumLength(500);
    }
}

public class ReviewReportFlagDtoValidator : AbstractValidator<ReviewReportFlagDto> {
    private static readonly string[] AllowedStatuses =
    {
        ReportFlagConstants.Reviewed,
        ReportFlagConstants.Resolved,
        ReportFlagConstants.Rejected,
        ReportFlagConstants.Dismissed
    };

    public ReviewReportFlagDtoValidator() {
        RuleFor(x => x.Status)
            .Must(s => AllowedStatuses.Contains(s))
            .WithMessage("Invalid flag review status.");
    }
}