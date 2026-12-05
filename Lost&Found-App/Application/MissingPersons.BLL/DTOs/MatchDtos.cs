namespace MissingPersons.BLL.DTOs;

public class MatchReportSummaryDto {
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string? UserFullName { get; set; }
    public string? ReportType { get; set; }
    public string? TargetType { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime? EventDate { get; set; }
    public string? City { get; set; }
    public string? Address { get; set; }
    public string? Status { get; set; }
    public string? PrimaryImageUrl { get; set; }
    public PersonDetailDto? PersonDetail { get; set; }
    public ItemDetailDto? ItemDetail { get; set; }
}

public class MatchDto {
    public int Id { get; set; }
    public int LostReportId { get; set; }
    public int FoundReportId { get; set; }
    public double TotalScore { get; set; }
    public double LocationScore { get; set; }
    public double DateScore { get; set; }
    public double DescriptionScore { get; set; }
    public double ImageScore { get; set; }
    public string Status { get; set; } = null!;
    public DateTime? CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public int? ConversationId { get; set; }
    public MatchReportSummaryDto? LostReport { get; set; }
    public MatchReportSummaryDto? FoundReport { get; set; }
}