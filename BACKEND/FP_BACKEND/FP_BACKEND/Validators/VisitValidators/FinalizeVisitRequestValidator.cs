using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.VisitValidators
{
    public class FinalizeVisitRequestValidator : AbstractValidator<FinalizeVisitRequest>
    {
        public FinalizeVisitRequestValidator()
        {
            RuleFor(x => x.VisitId)
                .GreaterThan(0).WithMessage("VisitId must be greater than 0");
        }
    }
}
