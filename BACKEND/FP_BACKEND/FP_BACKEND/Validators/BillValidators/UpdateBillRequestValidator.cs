using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.BillValidators
{
    public class UpdateBillRequestValidator : AbstractValidator<UpdateBillRequest>
    {
        public UpdateBillRequestValidator()
        {
            RuleFor(x => x.BillId)
                .GreaterThan(0).WithMessage("BillId must be greater than 0");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0).When(x => x.TotalAmount.HasValue)
                .WithMessage("TotalAmount cannot be negative");
        }
    }
}
