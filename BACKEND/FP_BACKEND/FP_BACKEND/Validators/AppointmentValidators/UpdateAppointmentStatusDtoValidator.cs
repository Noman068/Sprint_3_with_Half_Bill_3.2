using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.AppointmentValidators
{
    public class UpdateAppointmentStatusDtoValidator : AbstractValidator<UpdateAppointmentStatusDto>
    {
        public UpdateAppointmentStatusDtoValidator()
        {
            RuleFor(x => x.AppointmentId)
                .GreaterThan(0).WithMessage("AppointmentId must be greater than 0");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required")
                .Must(s => new[] { "Scheduled", "Pending", "Cancelled", "Completed" }.Contains(s))
                .WithMessage("Status must be Scheduled, Pending, Cancelled, or Completed");
        }
    }
}
