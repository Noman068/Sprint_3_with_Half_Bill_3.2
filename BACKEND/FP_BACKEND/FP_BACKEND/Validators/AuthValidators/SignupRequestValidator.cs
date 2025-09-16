using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.AuthValidators
{
    public class SignupRequestValidator : AbstractValidator<SignupRequest>
    {
        public SignupRequestValidator()
        {
            RuleFor(x => x.Firstname)
                .NotEmpty().WithMessage("First name is required")
                .Matches("^[a-zA-Z]+$").WithMessage("First name must contain only alphabets")
                .MaximumLength(50).WithMessage("First name cannot exceed 50 characters");

            RuleFor(x => x.Lastname)
                .NotEmpty().WithMessage("Last name is required")
                .Matches("^[a-zA-Z]+$").WithMessage("Last name must contain only alphabets")
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters");

            RuleFor(x => x.email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.PasswordHash).WithMessage("Passwords do not match");

            RuleFor(x => x.phone)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches("^[0-9]{11}$").WithMessage("Phone number must contain exactly 11 digits");

            RuleFor(x => x.address)
                .NotEmpty().WithMessage("Address is required")
                .MaximumLength(200).WithMessage("Address cannot exceed 200 characters");

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Role is required");

            RuleFor(x => x.RoleId)
                .GreaterThan(0).WithMessage("RoleId must be greater than 0");
        }
    }
}
