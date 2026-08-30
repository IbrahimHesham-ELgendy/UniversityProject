using FluentValidation;

namespace University.Application.Features.Semesters.Commands.CreateSemester
{
    public class CreateSemesterCommandValidator : AbstractValidator<CreateSemesterCommand>
    {
        public CreateSemesterCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Semester name is required.")
                .MaximumLength(50).WithMessage("Semester name must not exceed 50 characters.");

            RuleFor(x => x.AcademicYear)
                .NotEmpty().WithMessage("Academic year is required.")
                .Matches(@"^\d{4}-\d{4}$").WithMessage("Academic year must be in format 'YYYY-YYYY'.")
                .Must(BeValidAcademicYear).WithMessage("Academic year must be consecutive years (e.g. 2026-2027).");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Invalid semester type.");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Start date is required.")
                .GreaterThan(DateTime.UtcNow).WithMessage("Start date must be in the future.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(x => x.StartDate)
                .WithMessage("End date must be after start date.");

            RuleFor(x => x.RegistrationStartDate)
                .NotEmpty().WithMessage("Registration start date is required.")
                .LessThan(x => x.StartDate)
                .WithMessage("Registration must open before semester starts.");

            RuleFor(x => x.RegistrationEndDate)
                .NotEmpty().WithMessage("Registration end date is required.")
                .GreaterThan(x => x.RegistrationStartDate)
                .WithMessage("Registration end date must be after registration start date.")
                .LessThanOrEqualTo(x => x.StartDate)
                .WithMessage("Registration must close before or on semester start date.");
        }

        private bool BeValidAcademicYear(string academicYear)
        {
            var parts = academicYear.Split('-');
            if (parts.Length != 2) return false;

            return int.TryParse(parts[0], out var firstYear)
                && int.TryParse(parts[1], out var secondYear)
                && secondYear == firstYear + 1;
        }
    }
}
