using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MyCV.Core.Entities;
using MyCV.Infrastructure.Entities;
using Npgsql.EntityFrameworkCore.PostgreSQL;

namespace MyCV.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public DbSet<ProfileSection> ProfileSections => Set<ProfileSection>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.SocialLinks)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => SerializeLinks(v ?? new Dictionary<string, string?>()),
                    v => DeserializeLinks(v),
                    new ValueComparer<Dictionary<string, string?>>(
                        (d1, d2) => SerializeLinks(d1 ?? new Dictionary<string, string?>()) == SerializeLinks(d2 ?? new Dictionary<string, string?>()),
                        d => SerializeLinks(d ?? new Dictionary<string, string?>()).GetHashCode(),
                        d => DeserializeLinks(SerializeLinks(d ?? new Dictionary<string, string?>()))
                    )
                );

            entity.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(u => u.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        builder.Entity<ProfileSection>(entity =>
        {
            entity.Property(p => p.Content)
                .HasConversion(
                    v => v.RootElement.GetRawText(),
                    v => ParseJson(v))
                .HasColumnType("jsonb");
            entity.HasIndex(p => new { p.UserId, p.Type });
        });

        builder.Entity<Template>(entity =>
        {
            entity.Property(t => t.StructureConfig)
                .HasConversion(
                    v => v.RootElement.GetRawText(),
                    v => ParseJson(v))
                .HasColumnType("jsonb");
            entity.HasIndex(t => t.Status);
            entity.HasIndex(t => t.Slug).IsUnique();
            entity.HasIndex(t => t.Category);
        });

        builder.Entity<Resume>(entity =>
        {
            entity.Property(r => r.DataSnapshot)
                .HasConversion(
                    v => v.RootElement.GetRawText(),
                    v => ParseJson(v))
                .HasColumnType("jsonb");
            entity.HasIndex(r => r.Slug).IsUnique();
            entity.HasIndex(r => r.UserId);
        });

        builder.Entity<Report>(entity =>
        {
            entity.HasIndex(r => r.Status);
            entity.HasIndex(r => r.TargetId);
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(r => new { r.UserId, r.Token }).IsUnique();
        });
    }

    private static string SerializeLinks(Dictionary<string, string?> links)
    {
        var safeLinks = links ?? new Dictionary<string, string?>();
        return JsonSerializer.Serialize(safeLinks, new JsonSerializerOptions());
    }

    private static Dictionary<string, string?> DeserializeLinks(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? new Dictionary<string, string?>()
            : JsonSerializer.Deserialize<Dictionary<string, string?>>(value, new JsonSerializerOptions()) ?? new Dictionary<string, string?>();
    }

    private static JsonDocument ParseJson(string json)
    {
        return JsonDocument.Parse(json);
    }
}

