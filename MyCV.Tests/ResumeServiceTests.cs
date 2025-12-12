using System.Text.Json;
using MyCV.Core.DTOs.Resumes;
using MyCV.Core.Entities;
using MyCV.Infrastructure.Services;
using MyCV.Tests.Helpers;

namespace MyCV.Tests;

public class ResumeServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldPersistSnapshotWithSectionsAndTemplate()
    {
        var db = InMemoryDbHelper.CreateContext(Guid.NewGuid().ToString());
        var slugService = new SlugService();
        var template = new Template
        {
            Id = Guid.NewGuid(),
            Name = "Modern",
            Slug = "modern",
            StructureConfig = JsonDocument.Parse("""{"layout":"one-column"}""")
        };
        db.Templates.Add(template);

        var section = new ProfileSection
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Type = Core.Enums.ProfileSectionType.Experience,
            Content = JsonDocument.Parse("""{"company":"ABC"}"""),
            OrderIndex = 1
        };
        db.ProfileSections.Add(section);
        await db.SaveChangesAsync();

        var service = new ResumeService(db, slugService);
        var request = new ResumeCreateRequest
        {
            TemplateId = template.Id,
            Title = "My CV",
            ProfileSectionIds = new List<Guid> { section.Id },
            IsPublic = true
        };

        var resume = await service.CreateAsync(section.UserId, request);

        Assert.Equal(template.Id, resume.TemplateId);
        Assert.Equal(section.UserId, resume.UserId);
        Assert.True(resume.IsPublic);
        Assert.NotNull(resume.DataSnapshot);
        var root = resume.DataSnapshot.RootElement;
        Assert.Equal("one-column", root.GetProperty("template").GetProperty("config").GetProperty("layout").GetString());
        Assert.Single(root.GetProperty("sections").EnumerateArray());
    }
}

