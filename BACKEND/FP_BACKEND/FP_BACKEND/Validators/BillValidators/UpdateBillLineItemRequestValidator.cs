using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.BillValidators
{
    public class UpdateBillLineItemRequestValidator : AbstractValidator<UpdateBillLineItemRequest>
    {
        public UpdateBillLineItemRequestValidator()
        {
            RuleFor(x => x.LineItemId)
                .GreaterThan(0).WithMessage("LineItemId must be greater than 0");

            RuleFor(x => x.Description)
                .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Description))
                .WithMessage("Description cannot exceed 200 characters");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).When(x => x.Quantity.HasValue)
                .WithMessage("Quantity must be greater than 0");

            RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0).When(x => x.UnitPrice.HasValue)
                .WithMessage("UnitPrice must be zero or greater");
        }
    }
}
