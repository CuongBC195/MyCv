using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using MyCV.Core.DTOs.Profile;

namespace MyCV.Tests.Integration;

public class AuthProfileFlowTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthProfileFlowTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Register_Login_ProfileMe_ShouldReturnProfile()
    {
        var client = _factory.CreateClient();
        var email = $"user{Guid.NewGuid():N}@test.com";
        const string password = "Password1!";

        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<MyCV.Infrastructure.Entities.ApplicationUser>>();
            var user = new MyCV.Infrastructure.Entities.ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = "Tester"
            };
            var create = await userManager.CreateAsync(user, password);
            Assert.True(create.Succeeded, string.Join(", ", create.Errors.Select(e => e.Description)));
        }

        var loginResp = await client.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = password });
        Assert.True(loginResp.IsSuccessStatusCode, await loginResp.Content.ReadAsStringAsync());
        var loginJson = await loginResp.Content.ReadFromJsonAsync<JsonDocument>();
        var access = loginJson!.RootElement.GetProperty("Data").GetProperty("AccessToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(access));
        var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().ReadJwtToken(access);
        Assert.Contains(System.Security.Claims.ClaimTypes.NameIdentifier, token.Claims.Select(c => c.Type));
        var idVal = token.Claims.First(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier).Value;
        Assert.True(Guid.TryParse(idVal, out _), idVal);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access);

        var meResp = await client.GetAsync("/api/profile/me");
        Assert.True(meResp.IsSuccessStatusCode, await meResp.Content.ReadAsStringAsync());
        var meJson = await meResp.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.Equal(email, meJson!.RootElement.GetProperty("Data").GetProperty("Email").GetString());

        var update = new UpdateProfileRequest
        {
            FullName = "Tester Updated",
            Bio = "Hello",
            SocialLinks = new Dictionary<string, string?> { { "github", "https://github.com/tester" } }
        };
        var updateResp = await client.PutAsJsonAsync("/api/profile/me", update);
        Assert.True(updateResp.IsSuccessStatusCode, await updateResp.Content.ReadAsStringAsync());
        var updateJson = await updateResp.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.Equal("Tester Updated", updateJson!.RootElement.GetProperty("Data").GetProperty("FullName").GetString());
    }
}

