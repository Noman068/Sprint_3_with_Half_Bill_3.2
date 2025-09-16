using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.BillValidators
{
    public class DeleteBillRequestValidator : AbstractValidator<DeleteBillRequest>
    {
        public DeleteBillRequestValidator()
        {
            RuleFor(x => x.BillId)
                .GreaterThan(0).WithMessage("BillId must be greater than 0");
        }
    }
}
