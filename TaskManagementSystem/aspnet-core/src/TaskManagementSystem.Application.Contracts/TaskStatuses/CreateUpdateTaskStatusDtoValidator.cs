using FluentValidation;
using System.Text.RegularExpressions;

namespace TaskManagementSystem.TaskStatuses;

public class CreateUpdateTaskStatusDtoValidator : AbstractValidator<CreateUpdateTaskStatusDto>
{
    public CreateUpdateTaskStatusDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Name cannot be empty or whitespace.");

        RuleFor(x => x.Color)
            .NotEmpty()
            .WithMessage("Color is required.")
            .MaximumLength(20)
            .WithMessage("Color must not exceed 20 characters.")
            .Must(BeValidColor)
            .WithMessage("Color must be a valid hex color code (e.g., #FFFFFF) or color name.");

        RuleFor(x => x.Order)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Order must be a non-negative number.");
    }

    private bool BeValidColor(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
            return false;

        // Check if it's a valid hex color code
        var hexColorPattern = @"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$";
        return Regex.IsMatch(color, hexColorPattern);
    }
}