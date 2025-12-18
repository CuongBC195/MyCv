using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MyCV.Tests.Integration;

public class TemplateResumeFlowTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public TemplateResumeFlowTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateTemplate_Resume_PublicView_ShouldWork()
    {
        var client = _factory.CreateClient();
        var email = $"user{Guid.NewGuid():N}@test.com";
        var registerPayload = new { Email = email, Password = "Password1!", FullName = "Tester" };
        var regResp = await client.PostAsJsonAsync("/api/auth/register", registerPayload);
        Assert.True(regResp.IsSuccessStatusCode, await regResp.Content.ReadAsStringAsync());
        var regJson = await regResp.Content.ReadFromJsonAsync<JsonDocument>();
        var access = regJson!.RootElement.GetProperty("Data").GetProperty("AccessToken").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access);

        // Create profile section
        var sectionPayload = new
        {
            type = 3, // Skill
            content = new { skill = "C#" },
            orderIndex = 1
        };
        var secResp = await client.PostAsJsonAsync("/api/profile/sections", sectionPayload);
        Assert.True(secResp.IsSuccessStatusCode, await secResp.Content.ReadAsStringAsync());
        var secJson = await secResp.Content.ReadFromJsonAsync<JsonDocument>();
        var sectionId = secJson!.RootElement.GetProperty("Data").GetProperty("Id").GetGuid();

        // Create template
        var templatePayload = new
        {
            name = "Modern IT",
            category = "it",
            price = 0,
            structureConfig = new { layout = "one-column" }
        };
        var tplResp = await client.PostAsJsonAsync("/api/templates", templatePayload);
        Assert.True(tplResp.IsSuccessStatusCode, await tplResp.Content.ReadAsStringAsync());
        var tplJson = await tplResp.Content.ReadFromJsonAsync<JsonDocument>();
        var templateId = tplJson!.RootElement.GetProperty("Data").GetProperty("Id").GetGuid();

        // Create resume
        var resumePayload = new
        {
            templateId,
            title = "My Resume",
            profileSectionIds = new[] { sectionId },
            isPublic = true
        };
        var resResp = await client.PostAsJsonAsync("/api/resumes", resumePayload);
        Assert.True(resResp.IsSuccessStatusCode, await resResp.Content.ReadAsStringAsync());
        var resJson = await resResp.Content.ReadFromJsonAsync<JsonDocument>();
        var resumeSlug = resJson!.RootElement.GetProperty("Data").GetProperty("Slug").GetString();

        // Public view
        var viewResp = await client.GetAsync($"/api/resumes/{resumeSlug}/view");
        Assert.True(viewResp.IsSuccessStatusCode, await viewResp.Content.ReadAsStringAsync());
        var viewJson = await viewResp.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.Equal("My Resume", viewJson!.RootElement.GetProperty("Data").GetProperty("Title").GetString());
    }
}

