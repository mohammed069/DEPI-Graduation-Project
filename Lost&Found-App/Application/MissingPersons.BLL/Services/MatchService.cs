using MissingPersons.BLL.DTOs;
using MissingPersons.BLL.Models;
namespace MissingPersons.BLL.Services;

public class MatchService : IMatchService {
    private readonly IMatchRepository _matchRepo;
    private readonly IReportRepository _reportRepo;
    private readonly INotificationService _notifications;

    public MatchService(IMatchRepository matchRepo, IReportRepository reportRepo, INotificationService notifications)
    {
        _matchRepo = matchRepo;
        _reportRepo = reportRepo;
        _notifications = notifications;
    }

    public async Task<Result<int>> GenerateMatchesForReportAsync(int reportId) {
        var sourceReport = await _reportRepo.GetByIdWithDetailsAsync(reportId);
        if(sourceReport == null || sourceReport.ReportType == null || sourceReport.TargetType == null)
            return Result<int>.Failure(new Error("Match.ReportNotFound", "Source report not found."));

        var oppositeType = sourceReport.ReportType == ReportConstants.Lost
            ? ReportConstants.Found
            : ReportConstants.Lost;

        var candidates = await _matchRepo.GetCandidateReportsAsync(
            sourceReport.Id,
            oppositeType,
            sourceReport.TargetType);

        var newMatches = new List<Match>();
        var matchOwners = new List<(Match Match, int? LostUserId, int? FoundUserId)>();

        foreach (var candidate in candidates) {
            var lostReport = sourceReport.ReportType == ReportConstants.Lost ? sourceReport : candidate;
            var foundReport = sourceReport.ReportType == ReportConstants.Found ? sourceReport : candidate;

            if(lostReport.Id == foundReport.Id)
                continue;

            if(await _matchRepo.ExistsAsync(lostReport.Id, foundReport.Id))
                continue;

            var locationScore = CalculateLocationScore(lostReport, foundReport);
            var dateScore = CalculateDateScore(lostReport.EventDate, foundReport.EventDate);
            var descriptionScore = CalculateDescriptionAndAttributesScore(lostReport, foundReport);
            var imageScore = CalculateImageScore(lostReport, foundReport);

            var totalScore = Math.Round(
                (locationScore * 0.30) +
                (dateScore * 0.20) +
                (descriptionScore * 0.35) +
                (imageScore * 0.15), 2);

            totalScore = Math.Clamp(totalScore, 0, 100);

            if(totalScore < MatchConstants.MinimumMatchScore)
                continue;

            var match = new Match {
                LostReportId = lostReport.Id,
                FoundReportId = foundReport.Id,
                TotalScore = totalScore,
                LocationScore = Math.Round(locationScore, 2),
                DateScore = Math.Round(dateScore, 2),
                DescriptionScore = Math.Round(descriptionScore, 2),
                ImageScore = Math.Round(imageScore, 2),
                Status = MatchConstants.Pending,
                CreatedAt = DateTime.Now
            };
            newMatches.Add(match);
            matchOwners.Add((match, lostReport.UserId, foundReport.UserId));
        }

        if(newMatches.Count == 0)
            return Result<int>.Success(0);

        await _matchRepo.AddRangeAsync(newMatches);
        await _matchRepo.SaveChangesAsync();
        foreach (var item in matchOwners)
        {
            foreach (var userId in new[] { item.LostUserId, item.FoundUserId }.Distinct())
            {
                if (!userId.HasValue)
                    continue;

                await _notifications.CreateAsync(new CreateNotificationDtos
                {
                    UserId = userId.Value,
                    Type = NotificationConstants.NewMatch,
                    Message = "We found a possible match for your report.",
                    ReferenceType = NotificationConstants.MatchRef,
                    ReferenceId = item.Match.Id
                });
            }
        }

        return Result<int>.Success(newMatches.Count);
    }

    public async Task<Result<MatchDto>> GetByIdAsync(int matchId) {
        var match = await _matchRepo.GetByIdWithDetailsAsync(matchId);
        if(match == null)
            return Result<MatchDto>.Failure(NotFound);

        return Result<MatchDto>.Success(MapToDto(match));
    }

    public async Task<Result<List<MatchDto>>> GetByReportIdAsync(int reportId) {
        var matches = await _matchRepo.GetByReportIdAsync(reportId);
        return Result<List<MatchDto>>.Success(matches.Select(MapToDto).ToList());
    }

    public async Task<Result<List<MatchDto>>> GetMyMatchesAsync(int userId) {
        var matches = await _matchRepo.GetByUserIdAsync(userId);
        return Result<List<MatchDto>>.Success(matches.Select(MapToDto).ToList());
    }

    public async Task<Result<int>> AcceptAsync(int matchId, int userId) {
        var match = await _matchRepo.GetByIdWithDetailsAsync(matchId);
        if(match == null)
            return Result<int>.Failure(NotFound);

        var isParticipant = match.LostReport?.UserId == userId || match.FoundReport?.UserId == userId;
        if(!isParticipant)
            return Result<int>.Failure(Forbidden);

        if(match.Status != MatchConstants.Pending)
            return Result<int>.Failure(
                new Error("Match.AlreadyProcessed", "This match has already been processed."));

        match.Status = MatchConstants.Accepted;
        match.ConfirmedAt = DateTime.Now;

        if(match.LostReport != null) {
            match.LostReport.Status = "Matched";
            match.LostReport.UpdatedAt = DateTime.Now;
        }

        if(match.FoundReport != null) {
            match.FoundReport.Status = "Matched";
            match.FoundReport.UpdatedAt = DateTime.Now;
        }

        Conversation conversation;
        if(match.Conversation == null) {
            conversation = new Conversation {
                MatchId = match.Id,
                CreatedAt = DateTime.Now
            };
            await _matchRepo.AddConversationAsync(conversation);
        } else {
            conversation = match.Conversation;
        }

        try {
            _matchRepo.Update(match);
            await _matchRepo.SaveChangesAsync();
            return Result<int>.Success(conversation.Id);
        } catch(DbUpdateException) {
            return Result<int>.Failure(
                new Error("Match.AcceptFailed", "Could not accept the match."));
        }
    }

    public async Task<Result> RejectAsync(int matchId, int userId) {
        var match = await _matchRepo.GetByIdWithDetailsAsync(matchId);
        if(match == null)
            return Result.Failure(NotFound);

        var isParticipant = match.LostReport?.UserId == userId || match.FoundReport?.UserId == userId;
        if(!isParticipant)
            return Result.Failure(Forbidden);

        if(match.Status != MatchConstants.Pending)
            return Result.Failure(
                new Error("Match.AlreadyProcessed", "This match has already been processed."));

        match.Status = MatchConstants.Rejected;

        try {
            _matchRepo.Update(match);
            await _matchRepo.SaveChangesAsync();
            return Result.Success();
        } catch(DbUpdateException) {
            return Result.Failure(
                new Error("Match.RejectFailed", "Could not reject the match."));
        }
    }

    private static double CalculateLocationScore(Report lost, Report found) {
        if(lost.Latitude.HasValue && lost.Longitude.HasValue &&
            found.Latitude.HasValue && found.Longitude.HasValue) {
            var distanceKm = CalculateDistanceKm(
                lost.Latitude.Value, lost.Longitude.Value,
                found.Latitude.Value, found.Longitude.Value);

            if(distanceKm <= 1) return 100;
            if(distanceKm <= 5) return 85;
            if(distanceKm <= 15) return 65;
            if(distanceKm <= 50) return 40;
            return 10;
        }

        if(!string.IsNullOrWhiteSpace(lost.City) && !string.IsNullOrWhiteSpace(found.City)) {
            return string.Equals(lost.City.Trim(), found.City.Trim(), StringComparison.OrdinalIgnoreCase)
                ? 80
                : 15;
        }

        return 30;
    }

    private static double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2) {
        const double earthRadiusKm = 6371.0;
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return earthRadiusKm * c;
    }

    private static double DegreesToRadians(double degrees) => degrees * (Math.PI / 180.0);

    private static double CalculateDateScore(DateTime? lostDate, DateTime? foundDate) {
        if(!lostDate.HasValue || !foundDate.HasValue)
            return 50;

        var daysDiff = Math.Abs((foundDate.Value.Date - lostDate.Value.Date).TotalDays);

        if(daysDiff <= 1) return 100;
        if(daysDiff <= 3) return 85;
        if(daysDiff <= 7) return 70;
        if(daysDiff <= 30) return 45;
        return 15;
    }

    private static double CalculateDescriptionAndAttributesScore(Report lost, Report found) {
        var textScore = CalculateTextSimilarity(
            $"{lost.Title} {lost.Description}",
            $"{found.Title} {found.Description}");

        if(lost.TargetType == ReportConstants.Person && lost.PersonDetail != null && found.PersonDetail != null) {
            var attrScore = CalculatePersonAttributeScore(lost.PersonDetail, found.PersonDetail);
            return (textScore * 0.4) + (attrScore * 0.6);
        }

        if(lost.TargetType == ReportConstants.Item && lost.ItemDetail != null && found.ItemDetail != null) {
            var attrScore = CalculateItemAttributeScore(lost.ItemDetail, found.ItemDetail);
            return (textScore * 0.35) + (attrScore * 0.65);
        }

        return textScore;
    }

    private static double CalculatePersonAttributeScore(PersonDetail lost, PersonDetail found) {
        double points = 0;
        double maxPoints = 0;

        if(!string.IsNullOrWhiteSpace(lost.PersonName) && !string.IsNullOrWhiteSpace(found.PersonName)) {
            maxPoints += 35;
            if(string.Equals(lost.PersonName.Trim(), found.PersonName.Trim(), StringComparison.OrdinalIgnoreCase))
                points += 35;
            else if(found.PersonName.Contains(lost.PersonName.Trim(), StringComparison.OrdinalIgnoreCase) ||
                     lost.PersonName.Contains(found.PersonName.Trim(), StringComparison.OrdinalIgnoreCase))
                points += 20;
        }

        if(!string.IsNullOrWhiteSpace(lost.Gender) && !string.IsNullOrWhiteSpace(found.Gender)) {
            maxPoints += 20;
            if(string.Equals(lost.Gender, found.Gender, StringComparison.OrdinalIgnoreCase))
                points += 20;
        }

        if(lost.Age.HasValue && found.Age.HasValue) {
            maxPoints += 20;
            var ageDiff = Math.Abs(lost.Age.Value - found.Age.Value);
            if(ageDiff <= 2) points += 20;
            else if(ageDiff <= 5) points += 12;
        }

        if(!string.IsNullOrWhiteSpace(lost.HairColor) && !string.IsNullOrWhiteSpace(found.HairColor)) {
            maxPoints += 12.5;
            if(string.Equals(lost.HairColor.Trim(), found.HairColor.Trim(), StringComparison.OrdinalIgnoreCase))
                points += 12.5;
        }

        if(!string.IsNullOrWhiteSpace(lost.EyeColor) && !string.IsNullOrWhiteSpace(found.EyeColor)) {
            maxPoints += 12.5;
            if(string.Equals(lost.EyeColor.Trim(), found.EyeColor.Trim(), StringComparison.OrdinalIgnoreCase))
                points += 12.5;
        }

        return maxPoints == 0 ? 50 : (points / maxPoints) * 100;
    }

    private static double CalculateItemAttributeScore(ItemDetail lost, ItemDetail found) {
        if(!string.IsNullOrWhiteSpace(lost.SerialNumber) && !string.IsNullOrWhiteSpace(found.SerialNumber) &&
            string.Equals(lost.SerialNumber.Trim(), found.SerialNumber.Trim(), StringComparison.OrdinalIgnoreCase)) {
            return 100;
        }

        double points = 0;
        double maxPoints = 0;

        if(lost.CategoryId.HasValue && found.CategoryId.HasValue) {
            maxPoints += 35;
            if(lost.CategoryId == found.CategoryId)
                points += 35;
        }

        if(!string.IsNullOrWhiteSpace(lost.Brand) && !string.IsNullOrWhiteSpace(found.Brand)) {
            maxPoints += 25;
            if(string.Equals(lost.Brand.Trim(), found.Brand.Trim(), StringComparison.OrdinalIgnoreCase))
                points += 25;
        }

        if(!string.IsNullOrWhiteSpace(lost.Model) && !string.IsNullOrWhiteSpace(found.Model)) {
            maxPoints += 20;
            if(string.Equals(lost.Model.Trim(), found.Model.Trim(), StringComparison.OrdinalIgnoreCase))
                points += 20;
        }

        if(!string.IsNullOrWhiteSpace(lost.Color) && !string.IsNullOrWhiteSpace(found.Color)) {
            maxPoints += 20;
            if(string.Equals(lost.Color.Trim(), found.Color.Trim(), StringComparison.OrdinalIgnoreCase))
                points += 20;
        }

        return maxPoints == 0 ? 50 : (points / maxPoints) * 100;
    }

    private static double CalculateTextSimilarity(string text1, string text2) {
        var separators = new[] { ' ', ',', '.', '!', '?', '-', '_', '\n', '\r', '\t' };

        var words1 = text1.ToLowerInvariant()
            .Split(separators, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 2)
            .ToHashSet();

        var words2 = text2.ToLowerInvariant()
            .Split(separators, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 2)
            .ToHashSet();

        if(words1.Count == 0 || words2.Count == 0)
            return 30;

        var intersection = words1.Intersect(words2).Count();
        var union = words1.Union(words2).Count();

        return union == 0 ? 0 : ((double)intersection / union) * 100;
    }

    private static double CalculateImageScore(Report lost, Report found) {
        var lostHashes = lost.ReportImages
            .Where(i => !string.IsNullOrWhiteSpace(i.ImageHash))
            .Select(i => i.ImageHash!.Trim())
            .ToList();

        var foundHashes = found.ReportImages
            .Where(i => !string.IsNullOrWhiteSpace(i.ImageHash))
            .Select(i => i.ImageHash!.Trim())
            .ToList();

        if(lostHashes.Count == 0 || foundHashes.Count == 0)
            return 50;

        foreach(var h1 in lostHashes) {
            foreach(var h2 in foundHashes) {
                if(string.Equals(h1, h2, StringComparison.OrdinalIgnoreCase))
                    return 100;
            }
        }

        return 25;
    }

    private static readonly Error NotFound =
        new("Match.NotFound", "Match not found.");

    private static readonly Error Forbidden =
        new("Match.Forbidden", "You are not allowed to manage this match.");

    private static MatchDto MapToDto(Match m) => new() {
        Id = m.Id,
        LostReportId = m.LostReportId ?? 0,
        FoundReportId = m.FoundReportId ?? 0,
        TotalScore = m.TotalScore ?? 0,
        LocationScore = m.LocationScore ?? 0,
        DateScore = m.DateScore ?? 0,
        DescriptionScore = m.DescriptionScore ?? 0,
        ImageScore = m.ImageScore ?? 0,
        Status = m.Status ?? MatchConstants.Pending,
        CreatedAt = m.CreatedAt,
        ConfirmedAt = m.ConfirmedAt,
        ConversationId = m.Conversation?.Id,
        LostReport = m.LostReport == null ? null : MapReportSummary(m.LostReport),
        FoundReport = m.FoundReport == null ? null : MapReportSummary(m.FoundReport)
    };

    private static MatchReportSummaryDto MapReportSummary(Report r) => new() {
        Id = r.Id,
        UserId = r.UserId,
        UserFullName = r.User?.FullName,
        ReportType = r.ReportType,
        TargetType = r.TargetType,
        Title = r.Title,
        Description = r.Description,
        EventDate = r.EventDate,
        City = r.City,
        Address = r.Address,
        Status = r.Status,
        PrimaryImageUrl = r.ReportImages
            .OrderByDescending(i => i.IsPrimary)
            .FirstOrDefault()?.ImageUrl,
        PersonDetail = r.PersonDetail == null ? null : new PersonDetailDto {
            PersonName = r.PersonDetail.PersonName,
            Age = r.PersonDetail.Age,
            Gender = r.PersonDetail.Gender,
            HairColor = r.PersonDetail.HairColor,
            EyeColor = r.PersonDetail.EyeColor,
            Height = r.PersonDetail.Height,
            ClothingDescription = r.PersonDetail.ClothingDescription,
            DistinguishingMarks = r.PersonDetail.DistinguishingMarks,
            MedicalCondition = r.PersonDetail.MedicalCondition,
            ContactPhoneForFamily = r.PersonDetail.ContactPhoneForFamily
        },
        ItemDetail = r.ItemDetail == null ? null : new ItemDetailDto {
            CategoryId = r.ItemDetail.CategoryId ?? 0,
            Brand = r.ItemDetail.Brand,
            Model = r.ItemDetail.Model,
            Color = r.ItemDetail.Color,
            SerialNumber = r.ItemDetail.SerialNumber,
            Size = r.ItemDetail.Size
        }
    };
}