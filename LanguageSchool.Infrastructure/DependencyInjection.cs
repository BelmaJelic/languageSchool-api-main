using LanguageSchool.Application.Abstractions;
using LanguageSchool.Infrastructure.Common;
using LanguageSchool.Infrastructure.Database;
using LanguageSchool.Infrastructure.Email;
using LanguageSchool.Infrastructure.Recaptcha;
using LanguageSchool.Infrastructure.Services;
using LanguageSchool.Shared.Constants;
using LanguageSchool.Shared.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace LanguageSchool.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment env)
    {
        // Typed ConnectionStrings + validation
        services.AddOptions<ConnectionStringsOptions>()
            .Bind(configuration.GetSection(ConnectionStringsOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // DbContext: InMemory for test environments; SQL Server otherwise
        services.AddDbContext<DatabaseContext>((sp, options) =>
        {
            if (env.IsTest())
            {
                options.UseInMemoryDatabase("IntegrationTestsDb");

                return;
            }

            var cs = sp.GetRequiredService<IOptions<ConnectionStringsOptions>>().Value.Main;
            options.UseSqlServer(cs);
        });

        // IAppDbContext mapping
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<DatabaseContext>());

        // Identity hasher
        services.AddScoped<IPasswordHasher<LanguageSchoolUserEntity>, PasswordHasher<LanguageSchoolUserEntity>>();

        // Token service (reads JwtOptions via IOptions<JwtOptions>)
        services.AddTransient<IJwtTokenService, JwtTokenService>();

        // HttpContext accessor + current user
        services.AddHttpContextAccessor();
        services.AddScoped<IAppCurrentUser, AppCurrentUser>();

        // TimeProvider (if used in handlers/services)
        services.AddSingleton<TimeProvider>(TimeProvider.System);

        // Email service
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.AddTransient<IEmailService, EmailService>();

        // reCAPTCHA service
        services.Configure<RecaptchaSettings>(configuration.GetSection(RecaptchaSettings.SectionName));
        services.AddHttpClient<IRecaptchaService, RecaptchaService>();

        // File storage service
        services.AddScoped<IFileStorageService, FileStorageService>();

        // PDF service
        services.AddScoped<IPdfService, PdfService>();

        return services;
    }
}