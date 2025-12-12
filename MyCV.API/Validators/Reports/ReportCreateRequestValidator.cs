using FluentValidation;
using MyCV.Core.DTOs.Reports;

namespace MyCV.API.Validators.Reports;

public class ReportCreateRequestValidator : AbstractValidator<ReportCreateRequest>
{
    public ReportCreateRequestValidator()
    {
        RuleFor(x => x.TargetId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

