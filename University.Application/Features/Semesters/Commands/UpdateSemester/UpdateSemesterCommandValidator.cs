using FluentValidation;

namespace University.Application.Features.Semesters.Commands.UpdateSemester
{
    public class UpdateSemesterCommandValidator : AbstractValidator<UpdateSemesterCommand>
    {
        public UpdateSemesterCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid Semester ID.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Semester name is required.")
                .MaximumLength(50).WithMessage("Semester name must not exceed 50 characters.");

            RuleFor(x => x.AcademicYear)
                .NotEmpty().WithMessage("Academic year is required.")
                .Matches(@"^\d{4}-\d{4}$").WithMessage("Academic year must be in format 'YYYY-YYYY'.")
                .Must(BeValidAcademicYear).WithMessage("Academic year must be consecutive years.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Invalid semester type.");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage("End date must be after start date.");

            RuleFor(x => x.RegistrationStartDate)
                .LessThan(x => x.StartDate)
                .WithMessage("Registration must open before semester starts.");

            RuleFor(x => x.RegistrationEndDate)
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
