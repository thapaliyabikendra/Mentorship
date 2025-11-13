using FluentValidation;
using System;

namespace TaskManagementSystem.Tasks;

public class CreateUpdateTaskItemDtoValidator : AbstractValidator<CreateUpdateTaskItemDto>
{
    public CreateUpdateTaskItemDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(300)
            .WithMessage("Title must not exceed 300 characters.")
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage("Title cannot be empty or whitespace.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Description must not exceed 2000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.DueDate)
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("Due date cannot be in the past.")
            .When(x => x.DueDate.HasValue);

        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .WithMessage("Project is required.");

        RuleFor(x => x.AssignedTo)
            .NotEmpty()
            .WithMessage("Assigned to is required.");

        RuleFor(x => x.Status)
            .NotEmpty()
            .WithMessage("Status is required.")
            .MaximumLength(50)
            .WithMessage("Status must not exceed 50 characters.");

        RuleFor(x => x.Priority)
            .NotEmpty()
            .WithMessage("Priority is required.")
            .MaximumLength(50)
            .WithMessage("Priority must not exceed 50 characters.");
    }
}