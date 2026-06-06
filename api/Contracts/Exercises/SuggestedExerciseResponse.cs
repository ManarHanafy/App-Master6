namespace api.Contracts.Exercises;

using System.Text.Json.Serialization;

public record SuggestedExerciseResponse(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("id_name")] string IdName,
    [property: JsonPropertyName("exercise_id")] int? ExerciseId,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("parameter")] string Parameter,
    [property: JsonPropertyName("score")] int Score,
    [property: JsonPropertyName("score_range")] string ScoreRange,
    [property: JsonPropertyName("reason")] string? Reason
);
