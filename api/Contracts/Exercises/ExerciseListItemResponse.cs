namespace api.Contracts.Exercises;

public record ExerciseListItemResponse(
    int Id,
    string Name,
    string Slug,
    string? ThumbnailUrl,
    string? Category,
    string? Difficulty,
    string? ShortDescription,
    int? DurationMinutes
);
