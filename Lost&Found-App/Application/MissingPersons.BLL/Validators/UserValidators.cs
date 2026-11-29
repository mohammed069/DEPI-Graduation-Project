using System;
using System.Collections.Generic;
using System.Text;

namespace MissingPersons.BLL.Validators
{
    
    public class UpdateUserProfileDtoValidator : AbstractValidator<UpdateUserProfileDto>
    {
        public UpdateUserProfileDtoValidator()
        {
            RuleFor(x => x.FullName)
                .Must(name => name == null || !string.IsNullOrWhiteSpace(name))
                .WithMessage("Full name cannot be empty.")
                .MaximumLength(100);

            RuleFor(x => x.ProfileImageUrl)
                .MaximumLength(500);
        }
    }

    public class UserLocationPreferenceDtoValidator : AbstractValidator<UserLocationPreferenceDto>
    {
        public UserLocationPreferenceDtoValidator()
        {
            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90)
                .When(x => x.Latitude.HasValue);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .When(x => x.Longitude.HasValue);

            RuleFor(x => x)
                .Must(x => x.Latitude.HasValue == x.Longitude.HasValue)
                .WithMessage("Latitude and Longitude must be provided together.");

            RuleFor(x => x.RadiusKm)
                .GreaterThan(0)
                .When(x => x.RadiusKm.HasValue);
        }
    }

    public class SubmitUserVerificationDtoValidator : AbstractValidator<SubmitUserVerificationDto>
    {
        public SubmitUserVerificationDtoValidator()
        {
            RuleFor(x => x.Method)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.DocumentUrl)
                .NotEmpty()
                .MaximumLength(500);
        }
    }








}

