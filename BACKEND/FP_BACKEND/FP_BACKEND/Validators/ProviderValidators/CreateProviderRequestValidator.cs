using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.ProviderValidators
{
    public class CreateProviderRequestValidator : AbstractValidator<CreateProviderRequest>
    {
        public CreateProviderRequestValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required")
                .Matches(@"^[A-Za-z]+$").WithMessage("First name should contain only alphabets");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required")
                .Matches(@"^[A-Za-z]+$").WithMessage("Last name should contain only alphabets");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^[0-9]{11}$").WithMessage("Phone number must be exactly 11 digits");

            RuleFor(x => x.EmergencyPhone)
                .NotEmpty().WithMessage("Emergency phone number is required")
                .Matches(@"^[0-9]{11}$").WithMessage("Emergency phone number must be exactly 11 digits");
        }
    }
}
