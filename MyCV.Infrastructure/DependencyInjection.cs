using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EFCore.NamingConventions;
using Minio;
using MyCV.Core.Interfaces;
using MyCV.Infrastructure.Entities;
using MyCV.Infrastructure.Pdf;
using MyCV.Infrastructure.Persistence;
using MyCV.Infrastructure.Services;
using MyCV.Infrastructure.Storage;
using MyCV.Shared;
using MyCV.Shared.Options;

namespace MyCV.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.Configure<StorageSettings>(configuration.GetSection("Storage"));
        services.Configure<PdfSettings>(configuration.GetSection("Pdf"));
        services.Configure<AdminSettings>(configuration.GetSection("Admin"));

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("Default"), o =>
                o.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery));
        });

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.ClaimsIdentity.UserIdClaimType = System.Security.Claims.ClaimTypes.NameIdentifier;
                options.ClaimsIdentity.UserNameClaimType = System.Security.Claims.ClaimTypes.Email;
                options.ClaimsIdentity.RoleClaimType = System.Security.Claims.ClaimTypes.Role;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddSignInManager()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<ITemplateService, TemplateService>();
        services.AddScoped<IResumeService, ResumeService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddSingleton<ISlugService, SlugService>();
        services.AddTransient<AdminSeeder>();

        services.AddScoped<IPdfService>(sp =>
        {
            var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<PdfSettings>>().Value;
            return new PuppeteerPdfService(options);
        });

        services.AddScoped<IFileStorage>(sp =>
        {
            var storageOptions = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<StorageSettings>>().Value;
            return storageOptions.Provider switch
            {
                Constants.StorageProviderMinio => new MinioFileStorage(sp.GetRequiredService<IMinioClient>(), storageOptions),
                _ => new LocalFileStorage(storageOptions)
            };
        });

        services.AddMinio(options =>
        {
            var storage = configuration.GetSection("Storage").Get<StorageSettings>() ?? new StorageSettings();
            options.WithEndpoint(storage.Minio.Endpoint);
            options.WithCredentials(storage.Minio.AccessKey, storage.Minio.SecretKey);
            if (storage.Minio.WithSsl)
            {
                options.WithSSL();
            }
        });

        return services;
    }
}

