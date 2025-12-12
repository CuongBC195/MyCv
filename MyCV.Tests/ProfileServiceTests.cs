using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyCV.Core.DTOs.Profile;
using MyCV.Infrastructure.Entities;
using MyCV.Infrastructure.Persistence;
using MyCV.Infrastructure.Services;

namespace MyCV.Tests;

public class ProfileServiceTests
{
    private static (ProfileService service, ApplicationUser user, ApplicationDbContext db) BuildService()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(opt => opt.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        var sp = services.BuildServiceProvider();
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "user@test.com",
            UserName = "user@test.com",
            FullName = "Test User"
        };
        userManager.CreateAsync(user, "Password1!").GetAwaiter().GetResult();
        var svc = new ProfileService(db, userManager);
        return (svc, user, db);
    }

    [Fact]
    public async Task CreateSection_ShouldStoreJsonbContent()
    {
        var (svc, user, db) = BuildService();
        var request = new ProfileSectionCreateRequest
        {
            Type = Core.Enums.ProfileSectionType.Skill,
            Content = JsonDocument.Parse("""{"skill":"C#"}""").RootElement,
            OrderIndex = 1
        };

        var section = await svc.CreateSectionAsync(user.Id, request);
        var stored = await db.ProfileSections.FindAsync(section.Id);

        Assert.NotNull(stored);
        Assert.Equal("C#", stored!.Content.RootElement.GetProperty("skill").GetString());
    }
}

