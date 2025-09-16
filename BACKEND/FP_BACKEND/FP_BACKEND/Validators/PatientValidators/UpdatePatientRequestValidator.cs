using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.PatientValidators
{
    public class UpdatePatientRequestValidator : AbstractValidator<UpdatePatientRequest>
    {
        public UpdatePatientRequestValidator()
        {
            RuleFor(x => x.PatientId)
                .GreaterThan(0).WithMessage("PatientId must be greater than 0");

            RuleFor(x => x.Firstname)
                .NotEmpty().WithMessage("Firstname is required")
                .MaximumLength(100).WithMessage("Firstname cannot exceed 100 characters")
                .Matches(@"^[A-Za-z]+$").WithMessage("Firstname should contain only alphabets");

            RuleFor(x => x.Lastname)
                .NotEmpty().WithMessage("Lastname is required")
                .MaximumLength(100).WithMessage("Lastname cannot exceed 100 characters")
                .Matches(@"^[A-Za-z]+$").WithMessage("Lastname should contain only alphabets");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Gender is required")
                .Must(g => g == "Male" || g == "Female" || g == "Other")
                .WithMessage("Gender must be Male, Female, or Other");

            RuleFor(x => x.UserAddress)
                .NotEmpty().WithMessage("Address is required")
                .MaximumLength(250).WithMessage("Address cannot exceed 250 characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.PhoneNo)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches("^[0-9]{11}$").WithMessage("Phone number must contain exactly 11 digits");

            RuleFor(x => x.EmergencyPhone)
                .NotEmpty().WithMessage("Emergency phone is required")
                .Matches("^[0-9]{11}$").WithMessage("Phone number must contain exactly 11 digits");
        }
    }
}
