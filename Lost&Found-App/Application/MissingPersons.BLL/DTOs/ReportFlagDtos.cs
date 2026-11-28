using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.DTOs
{
    public class CreateReportFlagDto
    {
        public int ReportId { get; set; }
        public int ReportedByUserId { get; set; }
        public string Reason { get; set; } = null!;
    }

    public class ReviewReportFlagDto
    {
        public string Status { get; set; } = null!;  
    }

    public class ReportFlagDto
    {
        public int Id { get; set; }
        public int? ReportId { get; set; }
        public int? ReportedByUserId { get; set; }
        public string Reason { get; set; } = null!;
        public string? Status { get; set; }
        public int? ReviewedByAdminId { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}
