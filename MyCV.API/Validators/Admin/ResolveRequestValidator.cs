using FluentValidation;
using MyCV.API.Controllers;

namespace MyCV.API.Validators.Admin;

public class ResolveRequestValidator : AbstractValidator<AdminController.ResolveRequest>
{
    public ResolveRequestValidator()
    {
        RuleFor(x => x.Note).NotEmpty().MaximumLength(500);
    }
}

