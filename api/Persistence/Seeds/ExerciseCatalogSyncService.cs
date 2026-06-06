using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using api.Entities;

namespace api.Persistence.Seeds;

public static class ExerciseCatalogSyncService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task SyncAsync(ApplicationDbContext db, string sourcePath, ILogger logger, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(sourcePath))
        {
            logger.LogWarning("Exercise sync skipped: source file not found at {Path}.", sourcePath);
            return;
        }

        ExerciseCatalogSource? source;
        await using (var stream = File.OpenRead(sourcePath))
        {
            source = await JsonSerializer.DeserializeAsync<ExerciseCatalogSource>(stream, JsonOptions, cancellationToken);
        }

        if (source?.Categories is null || source.Categories.Count == 0)
        {
            logger.LogWarning("Exercise sync skipped: EXX.json has no categories.");
            return;
        }

        var existingExercises = await db.Exercises.ToListAsync(cancellationToken);
        var byExternalId = existingExercises
            .Where(e => !string.IsNullOrWhiteSpace(e.ExternalId))
            .ToDictionary(e => e.ExternalId, StringComparer.OrdinalIgnoreCase);
        var bySlug = existingExercises
            .Where(e => !string.IsNullOrWhiteSpace(e.Slug))
            .ToDictionary(e => e.Slug, StringComparer.OrdinalIgnoreCase);
        var byName = existingExercises
            .Where(e => !string.IsNullOrWhiteSpace(e.Name))
            .ToDictionary(e => e.Name, StringComparer.OrdinalIgnoreCase);

        var inserted = 0;
        var updated = 0;
        var invalid = 0;
        var duplicates = 0;
        var sourceIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (category, entries) in source.Categories)
        {
            if (entries is null || entries.Count == 0)
                continue;

            foreach (var entry in entries)
            {
                var externalId = entry.Id?.Trim();
                var name = entry.Name?.Trim();
                if (string.IsNullOrWhiteSpace(externalId) || string.IsNullOrWhiteSpace(name))
                {
                    invalid++;
                    continue;
                }

                if (!sourceIds.Add(externalId))
                {
                    duplicates++;
                    continue;
                }

                var slug = BuildSlug(entry.Id!, name);
                var matched = FindExisting(byExternalId, bySlug, byName, externalId, slug, name);

                if (matched is null)
                {
                    var created = MapToExercise(new Exercise(), category, entry, externalId, slug, name);
                    db.Exercises.Add(created);
                    byExternalId[created.ExternalId] = created;
                    bySlug[created.Slug] = created;
                    byName[created.Name] = created;
                    inserted++;
                    continue;
                }

                MapToExercise(matched, category, entry, externalId, slug, name);
                matched.UpdatedAt = DateTime.UtcNow;
                byExternalId[matched.ExternalId] = matched;
                bySlug[matched.Slug] = matched;
                byName[matched.Name] = matched;
                updated++;
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Exercise sync completed. Inserted={Inserted} Updated={Updated} Invalid={Invalid} Duplicates={Duplicates} TotalStored={Total}.",
            inserted,
            updated,
            invalid,
            duplicates,
            await db.Exercises.CountAsync(cancellationToken));
    }

    private static Exercise? FindExisting(
        IReadOnlyDictionary<string, Exercise> byExternalId,
        IReadOnlyDictionary<string, Exercise> bySlug,
        IReadOnlyDictionary<string, Exercise> byName,
        string externalId,
        string slug,
        string name)
    {
        if (byExternalId.TryGetValue(externalId, out var byExt))
            return byExt;
        if (bySlug.TryGetValue(slug, out var bySlugValue))
            return bySlugValue;
        if (byName.TryGetValue(name, out var byNameValue))
            return byNameValue;
        return null;
    }

    private static Exercise MapToExercise(
        Exercise exercise,
        string category,
        ExerciseCatalogItem entry,
        string externalId,
        string slug,
        string name)
    {
        var goals = entry.Goals?.Where(g => !string.IsNullOrWhiteSpace(g)).Select(g => g.Trim()).Distinct().ToList() ?? [];
        var parameters = entry.Parameters?.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim().ToUpperInvariant()).Distinct().ToList() ?? [];
        var frequency = string.IsNullOrWhiteSpace(entry.Frequency) ? null : entry.Frequency.Trim();

        exercise.ExternalId = externalId;
        exercise.Slug = slug;
        exercise.Name = name;
        exercise.Category = category;
        exercise.Type = category;
        exercise.ShortDescription = goals.FirstOrDefault() ?? $"Recommended exercise for {category}.";
        exercise.FullDescription = goals.Count == 0 ? exercise.ShortDescription : string.Join(". ", goals);
        exercise.DurationMinutes = entry.DurationMinutes;
        exercise.Difficulty = ResolveDifficulty(entry.ScoreRanges);
        exercise.Instructions = frequency is null ? null : $"Frequency: {frequency}";
        exercise.Steps = goals;
        exercise.Benefits = goals;
        exercise.Notes = frequency;
        exercise.Tags = parameters;
        exercise.Metadata = JsonSerializer.Serialize(new
        {
            entry.ScoreRanges,
            entry.Frequency,
            entry.Parameters
        }, JsonOptions);
        exercise.IsActive = true;
        exercise.IsFeatured = false;
        exercise.IsPremium = false;

        return exercise;
    }

    private static string ResolveDifficulty(Dictionary<string, string>? scoreRanges)
    {
        if (scoreRanges is null || scoreRanges.Count == 0)
            return "beginner";

        var maxUpper = 0;
        foreach (var value in scoreRanges.Values)
        {
            if (string.IsNullOrWhiteSpace(value))
                continue;

            var parts = value.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 0)
                continue;

            var upperText = parts.Length > 1 ? parts[1] : parts[0];
            if (int.TryParse(upperText, out var upper))
                maxUpper = Math.Max(maxUpper, upper);
        }

        return maxUpper switch
        {
            <= 5 => "beginner",
            <= 10 => "intermediate",
            _ => "advanced"
        };
    }

    private static string BuildSlug(string id, string name)
    {
        var source = string.IsNullOrWhiteSpace(id) ? name : id;
        var normalized = source.Trim().ToLowerInvariant().Replace('_', '-');
        var sb = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            if (char.IsLetterOrDigit(ch) || ch == '-')
                sb.Append(ch);
        }

        var slug = sb.ToString().Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? Guid.NewGuid().ToString("N") : slug;
    }

    private sealed record ExerciseCatalogSource(
        [property: JsonPropertyName("categories")] Dictionary<string, List<ExerciseCatalogItem>> Categories
    );

    private sealed record ExerciseCatalogItem(
        [property: JsonPropertyName("id")] string? Id,
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("parameters")] List<string>? Parameters,
        [property: JsonPropertyName("goals")] List<string>? Goals,
        [property: JsonPropertyName("score_ranges")] Dictionary<string, string>? ScoreRanges,
        [property: JsonPropertyName("duration_minutes")] int? DurationMinutes,
        [property: JsonPropertyName("frequency")] string? Frequency
    );
}
