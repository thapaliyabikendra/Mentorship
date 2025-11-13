using FluentValidation;
using System;

namespace TaskManagementSystem.Projects;

public class CreateUpdateProjectDtoValidator : AbstractValidator<CreateUpdateProjectDto>
{
    public CreateUpdateProjectDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(200)
            .WithMessage("Name must not exceed 200 characters.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Name cannot be empty or whitespace.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description must not exceed 1000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("Start date is required.")
            .LessThanOrEqualTo(DateTime.Now.AddYears(10))
            .WithMessage("Start date cannot be more than 10 years in the future.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("End date must be after start date.")
            .When(x => x.EndDate.HasValue);

        RuleFor(x => x.Owner)
            .NotEmpty()
            .WithMessage("Owner is required.")
            .MaximumLength(100)
            .WithMessage("Owner must not exceed 100 characters.")
            .Must(owner => !string.IsNullOrWhiteSpace(owner))
            .WithMessage("Owner cannot be empty or whitespace.");
    }
}