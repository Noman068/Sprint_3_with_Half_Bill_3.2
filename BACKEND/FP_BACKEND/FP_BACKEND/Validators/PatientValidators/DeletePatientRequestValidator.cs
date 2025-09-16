using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.PatientValidators
{
    public class DeletePatientRequestValidator : AbstractValidator<DeletePatientRequest>
    {
        public DeletePatientRequestValidator()
        {
            RuleFor(x => x.PatientId)
                .GreaterThan(0).WithMessage("PatientId must be greater than 0");
        }
    }
}
