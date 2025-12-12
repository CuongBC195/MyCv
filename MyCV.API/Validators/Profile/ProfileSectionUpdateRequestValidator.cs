using FluentValidation;
using MyCV.Core.DTOs.Profile;

namespace MyCV.API.Validators.Profile;

public class ProfileSectionUpdateRequestValidator : AbstractValidator<ProfileSectionUpdateRequest>
{
    public ProfileSectionUpdateRequestValidator()
    {
        RuleFor(x => x.Content.ValueKind).NotEqual(System.Text.Json.JsonValueKind.Undefined);
    }
}

