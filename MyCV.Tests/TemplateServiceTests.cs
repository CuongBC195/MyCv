using MyCV.Core.DTOs.Templates;
using MyCV.Infrastructure.Services;
using MyCV.Tests.Helpers;

namespace MyCV.Tests;

public class TemplateServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldGenerateUniqueSlug_WhenNameDuplicates()
    {
        var db = InMemoryDbHelper.CreateContext(Guid.NewGuid().ToString());
        var slugService = new SlugService();
        var service = new TemplateService(db, slugService);

        var req = new TemplateCreateRequest
        {
            Name = "Modern CV",
            StructureConfig = System.Text.Json.JsonDocument.Parse("{}").RootElement
        };

        var t1 = await service.CreateAsync(Guid.NewGuid(), req);
        var t2 = await service.CreateAsync(Guid.NewGuid(), req);

        Assert.NotEqual(t1.Slug, t2.Slug);
    }
}

