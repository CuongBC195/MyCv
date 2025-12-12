using Microsoft.EntityFrameworkCore;
using MyCV.Infrastructure.Persistence;

namespace MyCV.Tests.Helpers;

internal static class InMemoryDbHelper
{
    public static ApplicationDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new ApplicationDbContext(options);
    }
}

