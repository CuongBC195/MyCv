using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MyCV.Infrastructure.Entities;
using MyCV.Shared;
using MyCV.Shared.Options;

namespace MyCV.Infrastructure.Services;

public class AdminSeeder
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly AdminSettings _settings;

    public AdminSeeder(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IOptions<AdminSettings> settings)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _settings = settings.Value;
    }

    public async Task SeedAsync()
    {
        if (!await _roleManager.RoleExistsAsync(Constants.RoleAdmin))
        {
            await _roleManager.CreateAsync(new IdentityRole<Guid>(Constants.RoleAdmin));
        }

        var admin = await _userManager.FindByEmailAsync(_settings.Email);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = _settings.Email,
                Email = _settings.Email,
                FullName = _settings.FullName
            };
            var createResult = await _userManager.CreateAsync(admin, _settings.Password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create admin user: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
            }
        }

        if (!await _userManager.IsInRoleAsync(admin, Constants.RoleAdmin))
        {
            await _userManager.AddToRoleAsync(admin, Constants.RoleAdmin);
        }
    }
}

