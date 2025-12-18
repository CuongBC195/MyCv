using FluentValidation;
using MyCV.Core.DTOs.Profile;

namespace MyCV.API.Validators.Profile;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleForEach(x => x.SocialLinks).ChildRules(link =>
        {
            link.RuleFor(v => v.Key).NotEmpty().MaximumLength(50);
            link.RuleFor(v => v.Value).MaximumLength(200);
        });
    }
}

