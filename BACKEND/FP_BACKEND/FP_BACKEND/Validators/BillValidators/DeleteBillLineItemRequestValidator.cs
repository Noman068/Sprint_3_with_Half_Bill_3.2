using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.BillValidators
{
    public class DeleteBillLineItemRequestValidator : AbstractValidator<DeleteBillLineItemRequest>
    {
        public DeleteBillLineItemRequestValidator()
        {
            RuleFor(x => x.LineItemId)
                .GreaterThan(0).WithMessage("LineItemId must be greater than 0");
        }
    }
}
