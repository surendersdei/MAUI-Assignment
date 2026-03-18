using AbhaMicroservice.Application.Configuration;
using AbhaMicroservice.Application.Interfaces.Infrastructure;
using AbhaMicroservice.Application.Interfaces.M1;
using AbhaMicroservice.Application.Interfaces.M2;
using AbhaMicroservice.Application.Interfaces.M3;
using AbhaMicroservice.Application.Services.M1;
using AbhaMicroservice.Application.Services.M2;
using AbhaMicroservice.Application.Services.M3;
using AbhaMicroservice.Infrastructure.HttpClients;
using AbhaMicroservice.Infrastructure.Services;
using Microsoft.OpenApi.Models;

namespace AbhaMicroservice.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAbdmConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AbdmSettings>(configuration.GetSection(AbdmSettings.SectionName));
        return services;
    }

    public static IServiceCollection AddAbdmHttpClients(this IServiceCollection services)
    {
        services.AddHttpClient<IAbdmAuthClient, AbdmAuthClient>();
        services.AddHttpClient<IAbdmHttpClient, AbdmHttpClient>();
        return services;
    }

    public static IServiceCollection AddAbdmServices(this IServiceCollection services)
    {
        // Infrastructure
        services.AddSingleton<ICryptoService, CryptoService>();

        // Application - M1
        services.AddScoped<IAbhaEnrollmentService, AbhaEnrollmentService>();

        // Application - M2
        services.AddScoped<IAbhaLoginService, AbhaLoginService>();

        // Application - M3
        services.AddScoped<IPhrConsentService, PhrConsentService>();

        return services;
    }

    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ABHA Microservice API",
                Version = "v1",
                Description = """
                    ABHA (Ayushman Bharat Health Account) Microservice for ABDM Integration.
                    
                    This microservice provides APIs for:
                    - **M1**: ABHA number enrollment via Aadhaar OTP or Mobile OTP
                    - **M2**: ABHA login, profile management, and ABHA card/QR code download
                    - **M3**: PHR address management, consent workflows, and health information exchange
                    
                    **Authentication**: Pass the user's ABHA token in the Authorization header as `Bearer <token>` 
                    for protected endpoints. The gateway token is managed internally.
                    """,
                Contact = new OpenApiContact
                {
                    Name = "ABDM Documentation",
                    Url = new Uri("https://sandbox.abdm.gov.in/docs/healthid")
                }
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your ABHA user bearer token here (obtained from M2 login endpoints)"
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

            var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);
        });

        return services;
    }
}
