namespace MissingPersons.BLL.DTOs;

public class AdminOverviewDto
{
    public int TotalUsers { get; set; }
    public int VerifiedUsers { get; set; }
    public int TotalMatches { get; set; }
    public int PendingVerifications { get; set; }
    public int PendingFlags { get; set; }

    // عدد البلاغات لكل حالة (Pending, Active, Matched...)
    public Dictionary<string, int> ReportsByStatus { get; set; } = new();
    public int TotalReports => ReportsByStatus.Values.Sum();
}

public class PendingVerificationDto
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Method { get; set; }
    public string? DocumentUrl { get; set; }
}
