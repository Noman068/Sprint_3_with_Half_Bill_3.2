using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.VisitValidators
{
    public class UpdateVisitRequestValidator : AbstractValidator<UpdateVisitRequest>
    {
        public UpdateVisitRequestValidator()
        {
            RuleFor(x => x.VisitId)
                .GreaterThan(0).WithMessage("VisitId must be greater than 0");

            RuleFor(x => x.Notes)
                .NotEmpty().WithMessage("Notes are required")
                .MaximumLength(1000).WithMessage("Notes cannot exceed 1000 characters");
        }
    }
}
