using Microsoft.EntityFrameworkCore;
using api.Contracts.Common;
using api.Contracts.Exercises;
using api.Persistence;

namespace api.Services;

public class ExerciseService(ApplicationDbContext db) : IExerciseService
{
    private static readonly HashSet<string> ValidParameters =
        new(StringComparer.OrdinalIgnoreCase) { "anx", "dep", "str", "slp", "soc", "cdt", "safe", "eng" };

    public async Task<PagedResponse<ExerciseListItemResponse>> GetAllAsync(ExerciseListQueryRequest request, CancellationToken cancellationToken = default)
    {
        var safePageNumber = Math.Max(1, request.PageNumber);
        var safePageSize = Math.Clamp(request.PageSize, 1, 100);
        var sortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "name" : request.SortBy.Trim().ToLowerInvariant();
        var sortDirection = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase) ? "desc" : "asc";

        var query = db.Exercises.AsNoTracking().AsQueryable();

        if (request.IsActive is not null)
            query = query.Where(e => e.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            var category = request.Category.Trim();
            query = query.Where(e => e.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(request.Difficulty))
        {
            var difficulty = request.Difficulty.Trim();
            query = query.Where(e => e.Difficulty == difficulty);
        }

        if (!string.IsNullOrWhiteSpace(request.Type))
        {
            var type = request.Type.Trim();
            query = query.Where(e => e.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(e =>
                e.Name.ToLower().Contains(term) ||
                (e.ShortDescription != null && e.ShortDescription.ToLower().Contains(term)) ||
                (e.Category != null && e.Category.ToLower().Contains(term)));
        }

        query = (sortBy, sortDirection) switch
        {
            ("duration", "desc") => query.OrderByDescending(e => e.DurationMinutes).ThenBy(e => e.Name),
            ("duration", _) => query.OrderBy(e => e.DurationMinutes).ThenBy(e => e.Name),
            ("difficulty", "desc") => query.OrderByDescending(e => e.Difficulty).ThenBy(e => e.Name),
            ("difficulty", _) => query.OrderBy(e => e.Difficulty).ThenBy(e => e.Name),
            ("category", "desc") => query.OrderByDescending(e => e.Category).ThenBy(e => e.Name),
            ("category", _) => query.OrderBy(e => e.Category).ThenBy(e => e.Name),
            ("createdat", "desc") => query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Name),
            ("createdat", _) => query.OrderBy(e => e.CreatedAt).ThenBy(e => e.Name),
            ("name", "desc") => query.OrderByDescending(e => e.Name),
            _ => query.OrderBy(e => e.Name)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((safePageNumber - 1) * safePageSize)
            .Take(safePageSize)
            .Select(e => new ExerciseListItemResponse(
                e.Id,
                e.Name,
                e.Slug,
                e.ThumbnailUrl,
                e.Category,
                e.Difficulty,
                e.ShortDescription,
                e.DurationMinutes))
            .ToListAsync(cancellationToken);

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)safePageSize);
        return new PagedResponse<ExerciseListItemResponse>(
            items,
            safePageNumber,
            safePageSize,
            totalCount,
            totalPages,
            safePageNumber < totalPages,
            safePageNumber > 1);
    }

    public async Task<ExerciseDetailsResponse?> GetByIdAsync(int exerciseId, CancellationToken cancellationToken = default)
    {
        return await db.Exercises
            .AsNoTracking()
            .Where(e => e.Id == exerciseId)
            .Select(e => new ExerciseDetailsResponse(
                e.Id,
                e.ExternalId,
                e.Slug,
                e.Name,
                e.ShortDescription,
                e.FullDescription,
                e.Category,
                e.Difficulty,
                e.Type,
                e.DurationMinutes,
                e.Calories,
                e.Intensity,
                e.Equipment,
                e.TargetMuscles,
                e.Instructions,
                e.Steps,
                e.Tips,
                e.Warnings,
                e.Benefits,
                e.Notes,
                e.ThumbnailUrl,
                e.Images,
                e.VideoUrl,
                e.Tags,
                e.Metadata,
                e.IsPremium,
                e.IsFeatured,
                e.IsActive,
                e.CreatedAt,
                e.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ExerciseDetailsResponse?> GetByExternalIdAsync(string externalId, CancellationToken cancellationToken = default)
    {
        var normalized = externalId.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
            return null;

        return await db.Exercises
            .AsNoTracking()
            .Where(e => e.ExternalId == normalized)
            .Select(e => new ExerciseDetailsResponse(
                e.Id,
                e.ExternalId,
                e.Slug,
                e.Name,
                e.ShortDescription,
                e.FullDescription,
                e.Category,
                e.Difficulty,
                e.Type,
                e.DurationMinutes,
                e.Calories,
                e.Intensity,
                e.Equipment,
                e.TargetMuscles,
                e.Instructions,
                e.Steps,
                e.Tips,
                e.Warnings,
                e.Benefits,
                e.Notes,
                e.ThumbnailUrl,
                e.Images,
                e.VideoUrl,
                e.Tags,
                e.Metadata,
                e.IsPremium,
                e.IsFeatured,
                e.IsActive,
                e.CreatedAt,
                e.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<SuggestedExerciseResponse>> GetSuggestedExercisesAsync(int userId, CancellationToken cancellationToken = default)
    {
        var suggestions = await db.SuggestedExercises
            .AsNoTracking()
            .Include(se => se.Exercise)
            .Where(se => se.UserId == userId)
            .OrderByDescending(se => se.Id)
            .Select(se => new SuggestedExerciseResponse(
                se.ExerciseCode,
                se.ExerciseCode,
                se.ExerciseId,
                se.Exercise != null ? se.Exercise.Name : null,
                se.Parameter,
                se.Score,
                se.ScoreRange,
                se.Reason))
            .ToListAsync(cancellationToken);

        return suggestions;
    }

    public async Task<ExerciseResponse?> UpdateAsync(int userId, int exerciseId, UpdateExerciseRequest request, CancellationToken cancellationToken = default)
    {
        var exercise = await db.SuggestedExercises
            .FirstOrDefaultAsync(se => se.Id == exerciseId && se.UserId == userId, cancellationToken);

        if (exercise is null)
            return null;

        exercise.Parameter = (request.Parameter ?? string.Empty).Trim().ToUpperInvariant();
        exercise.Score = request.Score;
        exercise.ScoreRange = (request.ScoreRange ?? string.Empty).Trim();
        await db.SaveChangesAsync(cancellationToken);

        return exercise.Adapt<ExerciseResponse>();
    }

    public async Task<bool> DeleteAsync(int userId, int exerciseId, CancellationToken cancellationToken = default)
    {
        var exercise = await db.SuggestedExercises
            .FirstOrDefaultAsync(se => se.Id == exerciseId && se.UserId == userId, cancellationToken);

        if (exercise is null)
            return false;

        db.SuggestedExercises.Remove(exercise);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int> DeleteByJournalAsync(int userId, int journalId, CancellationToken cancellationToken = default)
    {
        var exercises = await db.SuggestedExercises
            .Where(se => se.JournalEntryId == journalId && se.UserId == userId)
            .ToListAsync(cancellationToken);

        if (exercises.Count == 0)
            return 0;

        db.SuggestedExercises.RemoveRange(exercises);
        await db.SaveChangesAsync(cancellationToken);
        return exercises.Count;
    }

    public static bool IsValidParameter(string parameter) =>
        ValidParameters.Contains(parameter);
}
