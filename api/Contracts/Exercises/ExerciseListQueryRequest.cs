namespace api.Contracts.Exercises;

public record ExerciseListQueryRequest(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    string? Category = null,
    string? Difficulty = null,
    string? Type = null,
    bool? IsActive = true,
    string? SortBy = "name",
    string? SortDirection = "asc"
);
