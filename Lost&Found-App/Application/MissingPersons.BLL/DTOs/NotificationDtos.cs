using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.DTOs
{
    public class CreateNotificationDtos
    {
        public int UserId { get; set; }
        public string Type { get; set; } = null!;
        public string Message { get; set; } = null!;
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
    }
    public class NotificationDtos
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? Type { get; set; }
        public string? Message { get; set; }
        public int?ReferenceId { get; set; }
        public string?ReferenceType { get; set; }
        public bool IsRead { get; set; }
        public DateTime? CreatedAt { get; set; }

    }
}
