using CurexMind.API.Abstractions;
using CurexMind.API.Helpers;
using FluentValidation;
using CurexMind.API.Services;
using CurexMind.API.Services.Interface;
using CurexMind.API.Services.Interfaces;
using CurexMind.API.Settings;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;

namespace CurexMind.API.Extentions
{
    public static class DI
    {
        public static IServiceCollection AddDependansiesServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddConnectionConfig(configuration);
            services.AddControllerConfig();
            services.AddMapsterConfig();
            services.AddRegistrationConfig();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
 
            services.AddEndpointsApiExplorer();


            services.AddSwaggerGen(options =>
            {
                options.CustomSchemaIds(type => type.FullName);

                // ✅ JWT Bearer in Swagger
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token like: Bearer {your token}"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
            });

            services.AddAuthenticationConfig(configuration);

            return services;
        }

        private static IServiceCollection AddConnectionConfig(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is missing, empty, or unconfigured. Please set 'ConnectionStrings:DefaultConnection' via Environment Variables or User Secrets.");
            }

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 10,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                });
                options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
            });

            services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            return services;
        }

        private static IServiceCollection AddControllerConfig(this IServiceCollection services)
        {
            services.AddControllers();
            services.AddHttpContextAccessor();
            return services;
        }

        private static IServiceCollection AddMapsterConfig(this IServiceCollection services)
        {
            var mapsterConfig = TypeAdapterConfig.GlobalSettings;
            mapsterConfig.Scan(Assembly.GetExecutingAssembly());
            services.AddSingleton<IMapper>(new Mapper(mapsterConfig));
            return services;
        }

        private static IServiceCollection AddAuthenticationConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services
               .AddOptions<JwtOptions>()
               .BindConfiguration(JwtOptions.SectionName)
               .ValidateDataAnnotations()
               .ValidateOnStart();

            var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ??
                throw new InvalidOperationException($"Configuration section '{JwtOptions.SectionName}' not found or invalid.");

            if (string.IsNullOrWhiteSpace(jwtOptions.Key) || jwtOptions.Key.Length < 32 || jwtOptions.Key == "YOUR_JWT_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG")
            {
                throw new InvalidOperationException("JWT Key is missing, default, or shorter than 32 characters. Please set a secure key (at least 32 characters) via Environment Variables ('Jwt__Key') or User Secrets.");
            }

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key))
                };
            });

            return services;
        }

        private static IServiceCollection AddRegistrationConfig(this IServiceCollection services)
        {
            services.AddSingleton<IEncryptionService, AesEncryptionService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IUserHelpers, UserHelpers>();
            services.AddScoped<IStayService, StayService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IImageFileService, ImageFileService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IClinicService, ClinicService>();
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IPatientMedicalProfileService, PatientMedicalProfileService>();
            services.AddScoped<IDoctorScheduleService, DoctorScheduleService>();
            services.AddScoped<IPatientQueueService, PatientQueueService>();
            services.AddScoped<IClinicalEncounterService, ClinicalEncounterService>();
            services.AddScoped<IReceptionistWorkflowService, ReceptionistWorkflowService>();
            services.AddScoped<IMedicalRecordsService, MedicalRecordsService>();
            services.AddScoped<IInpatientService, InpatientService>();
            services.AddScoped<ISurgeryService, SurgeryService>();
            services.AddScoped<ILaboratoryService, LaboratoryService>();
            services.AddScoped<IRadiologyService, RadiologyService>();
            services.AddScoped<IPharmacyService, PharmacyService>();
            services.AddScoped<IEmergencyDepartmentService, EmergencyDepartmentService>();
            services.AddScoped<IBillingAndRcmService, BillingAndRcmService>();
            services.AddScoped<IEmrCdssService, EmrCdssService>();
            services.AddScoped<IInventoryAndCssdService, InventoryAndCssdService>();
            services.AddScoped<IQualityAndSafetyService, QualityAndSafetyService>();
            services.AddScoped<ITelemedicineAndRpmService, TelemedicineAndRpmService>();
            services.AddScoped<IEmpiAndPortalService, EmpiAndPortalService>();
            services.AddScoped<IClinicalTrialsAndBiobankService, ClinicalTrialsAndBiobankService>();
            services.AddScoped<IClinicalOrderSetService, ClinicalOrderSetService>();
            services.AddScoped<IMedicalPdfReportGenerator, MedicalPdfReportGenerator>();
            services.AddScoped<IQueueNotificationService, QueueNotificationService>();
            services.AddSignalR();

            services.AddSingleton<Microsoft.AspNetCore.Authorization.IAuthorizationPolicyProvider, CurexMind.API.Authentication.PermissionPolicyProvider>();
            services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, CurexMind.API.Authentication.PermissionAuthorizationHandler>();

            return services;
        }
    }
}
