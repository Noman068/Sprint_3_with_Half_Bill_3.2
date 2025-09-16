using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.AppointmentValidators
{
    public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
    {

        public CreateAppointmentDtoValidator()
        {
            RuleFor(x => x.PatientId)
                .GreaterThan(0).WithMessage("PatientId must be greater than 0");

            RuleFor(x => x.ProviderId)
                .GreaterThan(0).WithMessage("ProviderId must be greater than 0");

            RuleFor(x => x.AppointmentDate)
                .Must(date => date.Date >= DateTime.Now.Date)
                .WithMessage("Appointment date must be today or in the future");

            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("Start time is required");

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("End time is required")
                .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required")
                .Must(s => s == "Scheduled" || s == "Cancelled" || s == "Completed")
                .WithMessage("Status must be Scheduled, Pending, Cancelled, or Completed");
        }

    }
}
