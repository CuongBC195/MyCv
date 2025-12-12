using FluentValidation;
using MyCV.Core.DTOs.Resumes;

namespace MyCV.API.Validators.Resumes;

public class ResumeCreateRequestValidator : AbstractValidator<ResumeCreateRequest>
{
    public ResumeCreateRequestValidator()
    {
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ProfileSectionIds).NotEmpty();
    }
}

