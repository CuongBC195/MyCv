using FluentValidation;
using MyCV.Core.DTOs.Templates;

namespace MyCV.API.Validators.Templates;

public class TemplateUpdateRequestValidator : AbstractValidator<TemplateUpdateRequest>
{
    public TemplateUpdateRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.StructureConfig.ValueKind).NotEqual(System.Text.Json.JsonValueKind.Undefined);
    }
}

