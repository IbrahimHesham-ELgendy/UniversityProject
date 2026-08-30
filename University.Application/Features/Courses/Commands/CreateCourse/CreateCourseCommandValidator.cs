using FluentValidation;

namespace University.Application.Features.Courses.Commands.CreateCourse
{
    public class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
    {
        public CreateCourseCommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Course code is required.")
                .MaximumLength(10).WithMessage("Course code must not exceed 10 characters.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Course title is required.")
                .MaximumLength(100).WithMessage("Course title must not exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
                .When(x => x.Description is not null);

            RuleFor(x => x.CreditHours)
                .InclusiveBetween(1, 6).WithMessage("Credit hours must be between 1 and 6.");

            RuleFor(x => x.Capacity)
                .InclusiveBetween(5, 500).WithMessage("Capacity must be between 5 and 500.");

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0).WithMessage("Invalid Department ID.");

            RuleFor(x => x.SemesterId)
                .GreaterThan(0).WithMessage("Invalid Semester ID.");

            RuleFor(x => x.PrerequisiteIds)
                .Must(ids => ids.Distinct().Count() == ids.Count)
                .WithMessage("Duplicate prerequisite IDs are not allowed.")
                .When(x => x.PrerequisiteIds.Any());

            RuleForEach(x => x.PrerequisiteIds)
                .GreaterThan(0).WithMessage("Invalid prerequisite course ID.");
        }
    }
}
