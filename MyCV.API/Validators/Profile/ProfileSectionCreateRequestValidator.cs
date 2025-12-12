using FluentValidation;
using MyCV.Core.DTOs.Profile;

namespace MyCV.API.Validators.Profile;

public class ProfileSectionCreateRequestValidator : AbstractValidator<ProfileSectionCreateRequest>
{
    public ProfileSectionCreateRequestValidator()
    {
        RuleFor(x => x.Content.ValueKind).NotEqual(System.Text.Json.JsonValueKind.Undefined);
    }
}

