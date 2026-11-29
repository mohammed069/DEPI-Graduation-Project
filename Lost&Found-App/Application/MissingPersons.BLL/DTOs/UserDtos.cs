using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.DTOs
{

    public class UserProfileDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? ProfileImageUrl { get; set; }
    }

    public class UpdateUserProfileDto
    {
        public string? FullName { get; set; }
        public string? ProfileImageUrl { get; set; }
    }

    public class UserLocationPreferenceDto
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? RadiusKm { get; set; }
        public bool? NotifyEnabled { get; set; }
    }

    public class SubmitUserVerificationDto
    {
        public string Method { get; set; } = null!;
        public string DocumentUrl { get; set; } = null!;
    }

    public class UserVerificationDto
    {
        public int Id { get; set; }
        public string? Method { get; set; }
        public string? Status { get; set; }
        public string? DocumentUrl { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}
