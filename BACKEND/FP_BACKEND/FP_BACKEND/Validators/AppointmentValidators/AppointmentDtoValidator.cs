using FluentValidation;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Validators.AppointmentValidators
{
    public class AppointmentDtoValidator : AbstractValidator<AppointmentDto>
    {
        public AppointmentDtoValidator()
        {
            RuleFor(x => x.AppointmentId)
                .GreaterThan(0).WithMessage("AppointmentId must be greater than 0");

            RuleFor(x => x.PatientName)
                .NotEmpty().WithMessage("Patient name is required")
                .MaximumLength(100).WithMessage("Patient name cannot exceed 100 characters");

            RuleFor(x => x.ProviderName)
                .NotEmpty().WithMessage("Provider name is required")
                .MaximumLength(100).WithMessage("Provider name cannot exceed 100 characters");

            RuleFor(x => x.AppointmentDate)
                .Must(date => date.Date >= DateTime.Now.Date)
                .WithMessage("Appointment date must be today or in the future");

            RuleFor(x => x.EndTime)
                .GreaterThan(x => x.StartTime)
                .WithMessage("End time must be after start time");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required")
                .Must(s => new[] { "Scheduled", "Pending", "Cancelled", "Completed" }.Contains(s))
                .WithMessage("Status must be Scheduled, Pending, Cancelled, or Completed");
        }
    }
}
