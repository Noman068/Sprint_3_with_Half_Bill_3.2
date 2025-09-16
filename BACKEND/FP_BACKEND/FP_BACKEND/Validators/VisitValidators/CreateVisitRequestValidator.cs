using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.VisitValidators
{
    public class CreateVisitRequestValidator : AbstractValidator<CreateVisitRequest>
    {
        public CreateVisitRequestValidator()
        {
            RuleFor(x => x.AppointmentId)
                .GreaterThan(0).WithMessage("AppointmentId must be greater than 0");

            RuleFor(x => x.Notes)
                .NotEmpty().WithMessage("Notes are required")
                .MaximumLength(1000).WithMessage("Notes cannot exceed 1000 characters");
        }
    }
}
