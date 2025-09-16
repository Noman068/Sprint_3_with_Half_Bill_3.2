using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.TokenGenerator;
using FP_BACKEND.Repositories.ProviderRepo;
using FP_BACKEND.Repositories.PatientRepo;
using FP_BACKEND.Repositories.AuthRepo;
using FP_BACKEND.Repositories.AuditRepo;
using FP_BACKEND.Repositories.VisitRepo;
using FP_BACKEND.Repositories.BillLineItemRepo;
using FP_BACKEND.Repositories.AppointmentRepo;
using FP_BACKEND.Repositories.BillRepo;

using FP_BACKEND.Services.AppointmentSer;
using FP_BACKEND.Services.AuditSer;
using FP_BACKEND.Services.AuthSer;
using FP_BACKEND.Services.PatientSer;
using FP_BACKEND.Services.ProviderSer;
using FP_BACKEND.Services.VisitSer;
using FP_BACKEND.Services.BillSer;
using FP_BACKEND.Services.BillLineItemSer;

using FluentValidation;
using FluentValidation.AspNetCore;
using FP_BACKEND.Validators.AppointmentValidators; 

namespace FP_BACKEND.Infrastructure
{
    public static class Registerar
    {
        public static IServiceCollection Register(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();

            services.AddScoped<ISqlConnectionFactory>(sp =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                return new SqlConnectionFactory(connectionString!);
            });

         
            services.AddScoped<TokenService>();
            services.AddScoped<IAuditService, AuditService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAuditRepository, AuditRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IProviderService, ProviderService>();
            services.AddScoped<IProviderRepository, ProviderRepository>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IVisitService, VisitService>();
            services.AddScoped<IVisitRepository, VisitRepository>();
            services.AddScoped<IBillRepository, BillRepository>();
            services.AddScoped<IBillService, BillService>();
            services.AddScoped<IBillLineItemRepository, BillLineItemRepository>();
            services.AddScoped<IBillLineItemService, BillLineItemService>();

        
            services.AddFluentValidationAutoValidation()
                    .AddFluentValidationClientsideAdapters();

            services.AddValidatorsFromAssemblyContaining<CreateAppointmentDtoValidator>();

            return services;
        }
    }
}
