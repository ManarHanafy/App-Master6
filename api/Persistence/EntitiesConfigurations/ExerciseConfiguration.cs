using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using api.Entities;

namespace api.Persistence.EntitiesConfigurations;

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.ExternalId).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Slug).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(256);
        builder.Property(x => x.ShortDescription).HasMaxLength(1000);
        builder.Property(x => x.Category).HasMaxLength(200);
        builder.Property(x => x.Difficulty).HasMaxLength(50);
        builder.Property(x => x.Type).HasMaxLength(100);
        builder.Property(x => x.Intensity).HasMaxLength(50);
        builder.Property(x => x.ThumbnailUrl).HasMaxLength(1000);
        builder.Property(x => x.VideoUrl).HasMaxLength(1000);
        builder.Property(x => x.Metadata);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.IsPremium).HasDefaultValue(false);
        builder.Property(x => x.IsFeatured).HasDefaultValue(false);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        ConfigureStringList(builder, x => x.Equipment);
        ConfigureStringList(builder, x => x.TargetMuscles);
        ConfigureStringList(builder, x => x.Steps);
        ConfigureStringList(builder, x => x.Tips);
        ConfigureStringList(builder, x => x.Warnings);
        ConfigureStringList(builder, x => x.Benefits);
        ConfigureStringList(builder, x => x.Images);
        ConfigureStringList(builder, x => x.Tags);

        builder.HasIndex(x => x.ExternalId).IsUnique();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => new { x.IsActive, x.Category, x.Difficulty });
    }

    private static void ConfigureStringList(
        EntityTypeBuilder<Exercise> builder,
        System.Linq.Expressions.Expression<Func<Exercise, List<string>>> selector)
    {
        builder.Property(selector).HasConversion(
            value => JsonSerializer.Serialize(value ?? new List<string>(), JsonOptions),
            value => DeserializeList(value),
            new ValueComparer<List<string>>(
                (left, right) => (left ?? new List<string>()).SequenceEqual(right ?? new List<string>()),
                value => (value ?? new List<string>()).Aggregate(0, (acc, item) => HashCode.Combine(acc, item.GetHashCode(StringComparison.Ordinal))),
                value => (value ?? new List<string>()).ToList()));
    }

    private static List<string> DeserializeList(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new List<string>();

        try
        {
            var parsed = JsonSerializer.Deserialize<List<string>>(value, JsonOptions);
            return parsed ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }
}
