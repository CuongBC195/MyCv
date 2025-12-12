using FluentValidation;
using MyCV.Core.DTOs.Resumes;

namespace MyCV.API.Validators.Resumes;

public class ResumeUpdateRequestValidator : AbstractValidator<ResumeUpdateRequest>
{
    public ResumeUpdateRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DataSnapshot.ValueKind).NotEqual(System.Text.Json.JsonValueKind.Undefined);
    }
}

